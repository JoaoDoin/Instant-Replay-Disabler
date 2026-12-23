using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using Microsoft.Win32;
using System.IO;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

static class AppIcons {
    const string Key=@"HKEY_CURRENT_USER\Software\InstantReplayDisabler\Executables";
    static readonly Dictionary<string,ImageSource> cache=new Dictionary<string,ImageSource>(StringComparer.OrdinalIgnoreCase);
    public static void Remember(string path){
        string name=Path.GetFileName(path);
        cache.Remove(name);
        try{Registry.SetValue(Key,name,path);}catch(Exception){}
        Load(name,path);
    }
    static bool Load(string name,string path){
        try{
            if(string.IsNullOrEmpty(path)||path.Length<3||path[1]!=':'||path[2]!='\\'||
               !Path.GetFileName(path).Equals(name,StringComparison.OrdinalIgnoreCase)||!File.Exists(path))return false;
            using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(path)){
                if(icon==null)return false;
                var bitmap=Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
                bitmap.Freeze();
                cache[name]=bitmap;
                return true;
            }
        }catch(Exception){return false;}
    }
    static IEnumerable<string> InstallFolders(){
        foreach(string root in new[]{@"HKEY_LOCAL_MACHINE\SOFTWARE",@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node",@"HKEY_CURRENT_USER\SOFTWARE"}){
            string key=root+@"\Microsoft\Windows\CurrentVersion\Uninstall";
            string[] entries;
            try{
                var hive=root.StartsWith("HKEY_LOCAL")?Registry.LocalMachine:Registry.CurrentUser;
                using(var k=hive.OpenSubKey(key.Substring(key.IndexOf('\\')+1)))entries=k.GetSubKeyNames();
            }catch(Exception){continue;}
            foreach(string entry in entries){
                string dir;
                try{dir=Registry.GetValue(key+"\\"+entry,"InstallLocation",null) as string;}catch(Exception){continue;}
                if(!string.IsNullOrWhiteSpace(dir))yield return dir.Trim('"');
            }
        }
    }
    public static ImageSource Get(string app){
        try{
            string name=Path.GetFileName(app);
            if(!name.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return null;
            if(cache.ContainsKey(name)||Load(name,app))return cache[name];
            try{if(Load(name,Registry.GetValue(Key,name,null) as string))return cache[name];}catch(Exception){}
            foreach(var dir in InstallFolders()){
                try{if(Load(name,Path.Combine(dir,name)))return cache[name];}catch(ArgumentException){}
            }
            cache[name]=null;
        }catch(Exception){}
        return null;
    }
    public static void RetryMissing(){
        foreach(string name in new List<string>(cache.Keys))if(cache[name]==null)cache.Remove(name);
    }
}

class ReplayWindow:Window {
    static Brush ColorOf(string color){return (Brush)new BrushConverter().ConvertFromString("#"+color);}
    const string White="F3F6F9", Muted="AAB4C1", Accent="B4F36B";
    StackPanel rows=new StackPanel();
    TextBlock status=Label("",13,Muted),count=Label("",14,Accent);
    TextBox filter=new TextBox();
    List<Rule> rules=new List<Rule>();
    static TextBlock Label(string text,int size,string color,bool strong=false){
        return new TextBlock{Text=text,FontSize=size,Foreground=ColorOf(color),TextWrapping=TextWrapping.Wrap,
            FontWeight=strong?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
    }
    static Button ActionButton(string title,RoutedEventHandler click,bool primary=false){
        var b=new Button{Content=title,Background=ColorOf(primary?Accent:"303743"),Foreground=ColorOf(primary?"14210E":White),
            Padding=new Thickness(17,10,17,10),FontSize=14,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center,
            Cursor=System.Windows.Input.Cursors.Hand};
        b.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
        <Border Name='box' Background='{TemplateBinding Background}' CornerRadius='7' Padding='{TemplateBinding Padding}'>
        <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
        <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.82'/></Trigger>
        <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='White'/><Setter TargetName='box' Property='BorderThickness' Value='1'/></Trigger>
        </ControlTemplate.Triggers></ControlTemplate>");
        b.Click+=click;return b;
    }
    static DockPanel Pair(UIElement left,UIElement right){
        var group=new DockPanel();
        DockPanel.SetDock(right,Dock.Right);
        group.Children.Add(right);group.Children.Add(left);return group;
    }
    static Border Box(UIElement content,string color,int pad){
        return new Border{Background=ColorOf(color),Padding=new Thickness(pad),CornerRadius=new CornerRadius(9),Child=content};
    }
    public ReplayWindow(){
        Title="Instant Replay Disabler";Width=800;Height=600;MinWidth=650;MinHeight=470;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;Background=ColorOf("11151B");FontFamily=new FontFamily("Segoe UI");
        var main=new DockPanel{Margin=new Thickness(30,26,30,22)};Content=main;
        var top=new StackPanel(); DockPanel.SetDock(top,Dock.Top);main.Children.Add(top);
        top.Children.Add(Label("NVIDIA    /    PERFIS DO DRIVER",12,Accent,true));
        var title=Pair(Label("Instant Replay",32,White,true),ActionButton("＋  Bloquear aplicativo",Add,true));
        title.Margin=new Thickness(0,6,0,7);top.Children.Add(title);
        top.Children.Add(Label("Bloqueie o replay em jogos e aplicativos. Ao remover um bloqueio, volta a valer a configuração do driver.",14,Muted));
        var section=Pair(Label("Bloqueios personalizados",18,White,true),count);
        section.Margin=new Thickness(0,28,0,12);top.Children.Add(section);
        filter.Background=Brushes.Transparent;filter.BorderThickness=new Thickness(0);filter.Foreground=ColorOf(White);
        filter.CaretBrush=ColorOf(Accent);filter.FontSize=15;filter.VerticalContentAlignment=VerticalAlignment.Center;
        filter.TextChanged+=delegate{Render();};
        var search=new DockPanel();search.Children.Add(Label("Buscar   ",14,Muted));search.Children.Add(filter);
        var field=Box(search,"202630",10);field.Margin=new Thickness(0,0,10,0);
        var bar=Pair(field,ActionButton("Atualizar",delegate{RefreshList();}));bar.Margin=new Thickness(0,0,0,16);top.Children.Add(bar);
        status.Margin=new Thickness(0,16,0,0);DockPanel.SetDock(status,Dock.Bottom);main.Children.Add(status);
        main.Children.Add(new ScrollViewer{Content=rows,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        Loaded+=delegate{RefreshList();};
    }
    void Render(){
        rows.Children.Clear();
        foreach(var rule in rules){
            string names=rule.App;
            if(names.IndexOf(filter.Text.Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
            var data=new DockPanel{Margin=new Thickness(0,0,14,0)};
            var source=AppIcons.Get(names);
            FrameworkElement icon;
            if(source!=null)icon=new Image{Source=source};
            else{
                var letter=Label(string.IsNullOrEmpty(names)?"?":names.Substring(0,1).ToUpperInvariant(),16,Accent,true);
                letter.HorizontalAlignment=HorizontalAlignment.Center;
                icon=Box(letter,"303743",0);
            }
            icon.Width=icon.Height=32;
            icon.Margin=new Thickness(0,0,14,0);
            icon.VerticalAlignment=VerticalAlignment.Center;
            data.Children.Add(icon);
            data.Children.Add(Label(names,16,White,true));
            Rule current=rule;
            var item=Box(Pair(data,ActionButton("Remover",delegate{Remove(current);})),"1D232C",17);
            item.Margin=new Thickness(0,0,0,9);rows.Children.Add(item);
        }
        count.Text=rows.Children.Count+" de "+rules.Count;
        if(rows.Children.Count==0)rows.Children.Add(Box(Label(rules.Count==0?"Nenhum bloqueio na lista.":"Nenhum resultado para essa busca.",15,Muted),"1D232C",22));
    }
    void Error(Exception ex){
        status.Text="Não foi possível concluir a operação.";
        MessageBox.Show(this,ex is DllNotFoundException?"Driver NVIDIA de 64 bits não encontrado.":ex.Message,Title,MessageBoxButton.OK,MessageBoxImage.Warning);
    }
    void RefreshList(string note="Lista atualizada. As regras usam a opção 0x809D5F60 do driver."){
        try{using(var driver=new Driver())rules=driver.List();AppIcons.RetryMissing();Render();status.Text=note;}
        catch(Exception e){rows.Children.Clear();rules.Clear();count.Text="Indisponível";Error(e);}
    }
    bool Confirm(string message){
        var dialog=new Window{Title="Confirmar alteração",Owner=this,Width=520,SizeToContent=SizeToContent.Height,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize,Background=Background};
        var stack=new StackPanel{Margin=new Thickness(24)};
        stack.Children.Add(new ScrollViewer{Content=Label(message,15,White),MaxHeight=280,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,24,0,0)};
        var cancel=ActionButton("Cancelar",delegate{dialog.DialogResult=false;});cancel.IsCancel=true;cancel.Margin=new Thickness(0,0,12,0);
        buttons.Children.Add(cancel);buttons.Children.Add(ActionButton("Aplicar",delegate{dialog.DialogResult=true;},true));
        stack.Children.Add(buttons);dialog.Content=stack;return dialog.ShowDialog()==true;
    }
    const string RestartNotice="\n\nSe o aplicativo estiver aberto, será necessário reiniciá-lo para que a alteração tenha efeito.";
    void Add(object sender,RoutedEventArgs args){
        var file=new OpenFileDialog{Filter="Aplicativos (*.exe)|*.exe",Title="Escolha o executável do jogo ou aplicativo"};
        if(file.ShowDialog(this)!=true)return;
        try{
            string preview;
            using(var driver=new Driver())preview=driver.PrepareBlock(file.FileName);
            if(!Confirm("Deseja incluir "+file.SafeFileName+" na lista de bloqueios do Instant Replay?"+RestartNotice))return;
            using(var driver=new Driver()){
                if(driver.PrepareBlock(file.FileName)!=preview)throw new Exception("O perfil mudou. Tente novamente.");
                driver.Save();
            }
            AppIcons.Remember(file.FileName);
            filter.Clear();RefreshList("Regra salva. Reabra o aplicativo para testar o replay.");
        }catch(Exception e){Error(e);}
    }
    void Remove(Rule rule){
        if(!Confirm("Deseja remover "+rule.App+" da lista de bloqueios do Instant Replay?"+RestartNotice))return;
        try{
            using(var driver=new Driver()){driver.PrepareRemove(rule);driver.Save();}
            RefreshList("Bloqueio removido. Se "+rule.App+" estiver aberto, reinicie-o para aplicar a alteração.");
        }catch(Exception e){Error(e);}
    }
    [STAThread] public static void Main(){new Application().Run(new ReplayWindow());}
}

