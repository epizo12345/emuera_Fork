using MinorShift.Emuera.Runtime.Script.Statements.Expression;
using System.Collections.Generic;

namespace MinorShift.Emuera.Runtime.Script.Statements.Function;

internal sealed class FunctionMethodTerm : AExpression
{
    public FunctionMethodTerm(FunctionMethod meth, List<AExpression> args)
        : base(meth.ReturnType)
    {
        method = meth;
        arguments = args;
    }

    private FunctionMethod method;
    private List<AExpression> arguments;

    public override long GetIntValue(ExpressionMediator exm)
    {
        return method.GetIntValue(exm, arguments);
    }
    public override string GetStrValue(ExpressionMediator exm)
    {
        return method.GetStrValue(exm, arguments);
    }
    public override SingleTerm GetValue(ExpressionMediator exm)
    {
        return method.GetReturnValue(exm, arguments);
    }

    private struct RestructureFrame
    {
        public FunctionMethodTerm Term;
        public int NextIndex;
        public bool ArgIsConst;
    }

    public override AExpression Restructure(ExpressionMediator exm)
    {
        if (method.HasUniqueRestructure)
        {
            if (method.UniqueRestructure(exm, [.. arguments]) && method.CanRestructure)
                return GetValue(exm);
            return this;
        }

        // Iterative restructuring avoids deep native WASM stack frames on iOS WebKit
        // when deeply nested expressions (e.g. long operator/function chains) are restructured.
        bool hasNestedFunctionMethodTerm = false;
        for (int i = 0; i < arguments.Count; i++)
        {
            if (arguments[i] is FunctionMethodTerm child && !child.method.HasUniqueRestructure)
            {
                hasNestedFunctionMethodTerm = true;
                break;
            }
        }
        if (!hasNestedFunctionMethodTerm)
        {
            bool argIsConst = true;
            for (int i = 0; i < arguments.Count; i++)
            {
                if (arguments[i] == null)
                    continue;
                arguments[i] = arguments[i].Restructure(exm);
                argIsConst &= arguments[i] is SingleTerm;
            }
            if (method.CanRestructure && argIsConst)
                return GetValue(exm);
            return this;
        }

        var stack = new Stack<RestructureFrame>();
        stack.Push(new RestructureFrame { Term = this, NextIndex = 0, ArgIsConst = true });
        AExpression lastResult = this;

        while (stack.Count > 0)
        {
            var frame = stack.Pop();
            var args = frame.Term.arguments;
            int idx = frame.NextIndex;
            bool argIsConst = frame.ArgIsConst;

            bool pushedChild = false;
            while (idx < args.Count)
            {
                var arg = args[idx];
                if (arg == null)
                {
                    idx++;
                    continue;
                }
                if (arg is FunctionMethodTerm child && !child.method.HasUniqueRestructure)
                {
                    stack.Push(new RestructureFrame { Term = frame.Term, NextIndex = idx, ArgIsConst = argIsConst });
                    stack.Push(new RestructureFrame { Term = child, NextIndex = 0, ArgIsConst = true });
                    pushedChild = true;
                    break;
                }

                var restructured = arg.Restructure(exm);
                args[idx] = restructured;
                argIsConst &= restructured is SingleTerm;
                idx++;
            }

            if (pushedChild)
                continue;

            AExpression completed = (frame.Term.method.CanRestructure && argIsConst)
                ? frame.Term.GetValue(exm)
                : frame.Term;

            if (stack.Count == 0)
            {
                lastResult = completed;
                break;
            }

            var parent = stack.Pop();
            parent.Term.arguments[parent.NextIndex] = completed;
            parent.ArgIsConst &= completed is SingleTerm;
            parent.NextIndex++;
            stack.Push(parent);
        }

        return lastResult;
    }

}
