using System;
using System.Collections.Generic;
using System.Drawing;
using SkiaSharp;

namespace MinorShift.Emuera.UI.Game.Image;


internal sealed class ConstImage : AbstractImage
{
    public ConstImage(string name)
    { Name = name; }


    public readonly string Name;

#if WEB_RUNTIME
    // On WebAssembly, defer SKImage decoding/loading until an image is actually drawn,
    // and bound the resident SKImage cache so 4GB mobile devices do not hit browser OOM.
    private const int MaxCachedLazyImages = 64;
    private static readonly object LazyCacheLock = new();
    private static readonly LinkedList<ConstImage> LazyCacheLru = new();

    private string lazyPath;
    private int lazyWidth;
    private int lazyHeight;
    private LinkedListNode<ConstImage> lruNode;

    internal void CreateLazy(string path, int width, int height)
    {
        lazyPath = path;
        lazyWidth = width;
        lazyHeight = height;
    }

    internal override int PixelWidth => lazyPath != null ? lazyWidth : base.PixelWidth;
    internal override int PixelHeight => lazyPath != null ? lazyHeight : base.PixelHeight;

    public override SKImage Image
    {
        get
        {
            var img = base.Image;
            if (img != null || lazyPath == null || base.Bitmap != null)
                return img;

            lock (LazyCacheLock)
            {
                img = base.Image;
                if (img != null)
                    return img;

                img = SKImage.FromEncodedData(lazyPath);
                if (img == null)
                    return null;

                base.Image = img;
                lruNode = LazyCacheLru.AddLast(this);
                while (LazyCacheLru.Count > MaxCachedLazyImages)
                {
                    var oldest = LazyCacheLru.First;
                    if (oldest == null || oldest.Value == this)
                        break;
                    LazyCacheLru.RemoveFirst();
                    var victim = oldest.Value;
                    victim.lruNode = null;
                    victim.EvictLazyImageUnsafe();
                }
                return img;
            }
        }
        set => base.Image = value;
    }

    private void EvictLazyImageUnsafe()
    {
        var img = base.Image;
        if (img != null)
        {
            base.Image = null;
            img.Dispose();
        }
    }
#endif

    internal void CreateFrom(SKImage img)
    {
        if (base.Image != null)
            throw new Exception();
        try
        {
            base.Image = img;
        }
        catch
        {
            return;
        }
        return;
    }

    public override SKBitmap Bitmap
    {
        get
        {
            if (base.Bitmap != null) return base.Bitmap;
            var img = Image;
            if (img == null) return null;

            base.Bitmap = SKBitmap.FromImage(img);
#if WEB_RUNTIME
            lock (LazyCacheLock)
            {
                if (lruNode != null)
                {
                    LazyCacheLru.Remove(lruNode);
                    lruNode = null;
                }
                base.Image?.Dispose();
                base.Image = null;
            }
#else
            base.Image.Dispose();
            base.Image = null;
#endif
            return base.Bitmap;
        }
        set => base.Bitmap = value;
    }

    public override void Dispose()
    {
#if WEB_RUNTIME
        lock (LazyCacheLock)
        {
            if (lruNode != null)
            {
                LazyCacheLru.Remove(lruNode);
                lruNode = null;
            }
        }
        lazyPath = null;
#endif
        if (base.Bitmap == null && base.Image == null)
        {
            GC.SuppressFinalize(this);
            return;
        }
        if (canvas != null)
        {
            canvas.Dispose();
            canvas = null;
        }
        if (base.Bitmap != null)
        {
            base.Bitmap.Dispose();
            base.Bitmap = null;
        }
        base.Image?.Dispose();
        base.Image = null;
        GC.SuppressFinalize(this);
    }

    ~ConstImage()
    {
        Dispose();
    }


    public override bool IsCreated
    {
        get
        {
#if WEB_RUNTIME
            return base.Image != null || base.Bitmap != null || lazyPath != null;
#else
            return base.Image != null || base.Bitmap != null;
#endif
        }
    }
}
