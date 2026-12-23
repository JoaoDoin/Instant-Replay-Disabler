using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

class MakeIcon {
    static Brush Solid(string hex){return (Brush)new BrushConverter().ConvertFromString("#"+hex);}
    static LinearGradientBrush Fade(string a,string b){
        return new LinearGradientBrush(((SolidColorBrush)Solid(a)).Color,((SolidColorBrush)Solid(b)).Color,70);
    }
    static byte[] Render(int size){
        var visual=new DrawingVisual();
        using(var g=visual.RenderOpen()){
            g.PushTransform(new ScaleTransform(size/128.0,size/128.0));
            g.DrawRoundedRectangle(Fade("344051","151A22"),null,new Rect(2,2,124,124),30,30);
            g.DrawRoundedRectangle(Fade("232C38","10141B"),null,new Rect(4,4,120,120),28,28);
            // Counterclockwise replay loop with an integrated arrowhead.
            var lime=Fade("C7FF78","85DE35");
            var loop=Geometry.Parse("M 30,43 A 40,40 0 1 1 26,77");
            g.DrawGeometry(null,new Pen(lime,15){EndLineCap=PenLineCap.Round},loop);
            g.DrawGeometry(Solid("BCFA6D"),null,Geometry.Parse("M 14,26 Q 14,22 17,25 L 42,50 Q 45,53 41,53 L 17,53 Q 14,53 14,50 Z"));
            double half=Math.Round(size*0.112)*128/size;
            g.DrawRoundedRectangle(Solid("F7FAFF"),null,new Rect(64-half,64-half,2*half,2*half),5,5);
            g.Pop();
        }
        var image=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);
        image.Render(visual);
        var png=new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(image));
        using(var stream=new MemoryStream()){png.Save(stream);return stream.ToArray();}
    }
    [STAThread] static void Main(){
        int[] sizes={16,20,24,32,40,48,64,96,128,256};
        var images=Array.ConvertAll(sizes,Render);
        Directory.CreateDirectory("assets");
        using(var w=new BinaryWriter(File.Create("assets/Replay.ico"))){
            w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)sizes.Length);
            int offset=6+16*sizes.Length;
            for(int i=0;i<sizes.Length;i++){
                w.Write((byte)sizes[i]);w.Write((byte)sizes[i]);w.Write((ushort)0);
                w.Write((ushort)1);w.Write((ushort)32);
                w.Write(images[i].Length);w.Write(offset);offset+=images[i].Length;
            }
            foreach(var image in images)w.Write(image);
        }
        File.WriteAllBytes("assets/Replay.png",Render(256));
        
    }
}

