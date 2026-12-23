using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using P = System.IntPtr;

public sealed class Rule {
    public string App;
    public override string ToString(){return App;}
}

public unsafe sealed class Driver : IDisposable {
    const uint Id=0x809D5F60, Block=0x10000000;
    public const string Shared="_DISABLE_INSTANT_REPLAY";
    // NVIDIA nvapi.h: NVDRS_PROFILE_V1, APPLICATION_V1, SETTING_V1.
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Profile {
        public uint version;
        public fixed char name[2048];
        public uint gpu,builtin,count,settings;
        public string Name {get {fixed(char* n=name)return new string(n);}}
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct App {
        public uint version,builtin;
        public fixed char name[2048],friendly[2048],launcher[2048];
        public string Name {get {fixed(char* n=name)return new string(n);}}
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct Setting {
        public uint version;
        public fixed char name[2048];
        public uint id,type,location,builtin,valid;
        public fixed byte original[4100];
        public uint value;
        public fixed byte tail[4096];
    }
    [DllImport("nvapi64.dll",EntryPoint="nvapi_QueryInterface",CallingConvention=CallingConvention.Cdecl)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    static extern P Query(uint id);
    // Windows x64 uses one native calling convention.
    delegate int Init();
    delegate int Create(out P s);
    delegate int Session(P s);
    delegate int Info(P s,P p,ref Profile data);
    delegate int AddProfile(P s,ref Profile data,out P p);
    delegate int Find(P s,char* name,out P p,ref App app);
    delegate int Lookup(P s,char* name,out P p);
    delegate int EnumApp(P s,P p,uint start,ref uint count,ref App app);
    delegate int AddApp(P s,P p,ref App app);
    delegate int RemoveApp(P s,P p,char* name);
    delegate int Get(P s,P p,uint id,ref Setting data);
    delegate int Set(P s,P p,ref Setting data);
    static T Api<T>(uint id) where T:class {
        P ptr=Query(id);
        if(ptr==P.Zero)throw new Exception("The NVIDIA driver does not support this function.");
        return (T)(object)Marshal.GetDelegateForFunctionPointer(ptr,typeof(T));
    }
    static void Check(int code){
        if(code!=0)throw new Exception("NVAPI returned error "+code+". "+(code==-137?"Try running as administrator.":"Check your NVIDIA driver and refresh the list."));
    }
    P s;
    static uint V(int size){return 65536u+(uint)size;}
    public Driver(){
        if(sizeof(Setting)!=12320 || sizeof(Profile)!=4116 || sizeof(App)!=12296)throw new Exception("Invalid NVAPI structure layout.");
        Check(Api<Init>(0x0150e828)());
        try{Check(Api<Create>(0x0694d52e)(out s));Check(Api<Session>(0x375dbd6b)(s));}
        catch{Dispose();throw;}
    }
    public void Dispose(){
        if(s!=P.Zero)Api<Session>(0xdad9cff8)(s);
        s=P.Zero;
        Api<Init>(0xd22bdd7e)();
    }
    Profile Read(P p){
        Profile data=new Profile{version=V(sizeof(Profile))};
        Check(Api<Info>(0x61cd6fd6)(s,p,ref data));
        return data;
    }
    Setting Value(P p){
        Setting data=new Setting{version=V(sizeof(Setting))};
        int code=Api<Get>(0x73bf8338)(s,p,Id,ref data);
        if(code==-160)return new Setting{location=1};
        Check(code);
        if(data.type!=0)throw new Exception("The driver uses an unsupported data type for this setting.");
        return data;
    }
    static bool Local(Setting v){return v.location==0 && v.builtin==0;}
    static bool Blocked(Setting v){return Local(v)&&v.value==Block;}
    List<App> Applications(P p,Profile info){
        var apps=new List<App>();
        for(uint i=0;i<info.count;i++){
            App a=new App{version=V(sizeof(App))};
            uint n=1;
            Check(Api<EnumApp>(0x7fa2173a)(s,p,i,ref n,ref a));
            if(n!=1)throw new Exception("The driver returned an incomplete app list.");
            apps.Add(a);
        }
        return apps;
    }
    List<App> SharedApps(P p){
        Profile info=Read(p);
        var apps=Applications(p,info);
        if(info.builtin!=0 || info.settings!=1 || !Blocked(Value(p)) || apps.Exists(a=>a.builtin!=0))
            throw new Exception("The profile "+Shared+" does not match the expected settings. Check it in NVIDIA Profile Inspector. No changes were saved.");
        return apps;
    }
    public List<Rule> List(){
        P p=Locate(Shared);
        if(p==P.Zero)return new List<Rule>();
        return SharedApps(p).ConvertAll(a=>new Rule{App=a.Name});
    }
    static void Copy(string text,char* dst){
        if(text.Length>=2048)throw new Exception("The name is too long.");
        for(int i=0;i<text.Length;i++)dst[i]=text[i];
    }
    P Locate(string name){
        P p;
        char* buffer=stackalloc char[2048];
        Copy(name,buffer);buffer[name.Length]='\0';
        int code=Api<Lookup>(0x7e4a9a0b)(s,buffer,out p);
        if(code==-163)return P.Zero;
        Check(code);return p;
    }
    P FindExe(string name){
        P p;
        App app=new App{version=V(sizeof(App))};
        char* buffer=stackalloc char[2048];
        Copy(name,buffer);buffer[name.Length]='\0';
        int code=Api<Find>(0xeee566b2)(s,buffer,out p,ref app);
        if(code==-166)return P.Zero;
        Check(code);return p;
    }
    public string PrepareBlock(string path){
        string exe=Path.GetFileName(path).ToLowerInvariant();
        if(!exe.EndsWith(".exe")||exe.Length<=4)throw new Exception("Select an .exe file.");
        P owner=FindExe(path);
        if(owner==P.Zero)owner=FindExe(exe);
        if(owner!=P.Zero){
            string profile=Read(owner).Name;
            if(string.Equals(profile,Shared,StringComparison.OrdinalIgnoreCase))
                throw new Exception(exe+" is already blocked.");
            throw new Exception(exe+" already belongs to the profile “"+profile+"”. The app was left in place to preserve its settings.");
        }
        P p=Locate(Shared);
        bool create=p==P.Zero;
        if(create){
            Profile info=new Profile{version=V(sizeof(Profile))};
            Copy(Shared,info.name);
            Check(Api<AddProfile>(0xcc176068)(s,ref info,out p));
            Setting v=new Setting{version=V(sizeof(Setting)),id=Id,value=Block};
            Check(Api<Set>(0x577dd202)(s,p,ref v));
        }else SharedApps(p);
        App app=new App{version=V(sizeof(App))};
        Copy(exe,app.name);
        Check(Api<AddApp>(0x4347a9de)(s,p,ref app));
        if(!SharedApps(p).Exists(a=>a.Name.Equals(exe,StringComparison.OrdinalIgnoreCase)))
            throw new Exception("The driver did not confirm that the app was added.");
        return (create?"Create profile "+Shared+" and add "+exe:"Add "+exe+" to profile "+Shared)+
            "?\n\nThis rule applies to all files with the same name.";
    }
    public void PrepareRemove(Rule rule){
        P p=Locate(Shared);
        if(p==P.Zero || !SharedApps(p).Exists(a=>a.Name==rule.App))
            throw new Exception("The profile has changed. Refresh the list.");
        char* name=stackalloc char[2048];
        Copy(rule.App,name);
        name[rule.App.Length]='\0';
        Check(Api<RemoveApp>(0x2c694bc6)(s,p,name));
    }
    public void Save(){Check(Api<Session>(0xfcbc7e14)(s));}
}




