using System;
using System.Linq;
using System.Reflection;
using System.Windows.Controls;
class Probe {
 [STAThread] static void Main(){
 try{
 string before;
 using(var d=new Driver()){
 var list=d.List();
 before=string.Join("\n",list);
 Console.WriteLine(before);
 d.PrepareBlock(@"C:\ReplayTest\ird-test-63ab.exe");
 d.PrepareBlock(@"C:\ReplayTest\ird-test-63ac.exe");
 if(d.List().Count!=list.Count+2)throw new Exception("Failed to add apps");
 bool duplicate=false;
 try{d.PrepareBlock(@"C:\ReplayTest\ird-test-63ab.exe");}
 catch(Exception e){Console.WriteLine(e.Message);duplicate=e.Message.Contains("is already blocked");}
 if(!duplicate)throw new Exception("Duplicate entry");
 d.PrepareRemove(d.List().Single(r=>r.App=="ird-test-63ab.exe"));
 if(!d.List().Any(r=>r.App=="ird-test-63ac.exe"))throw new Exception("Another app was removed unexpectedly");
 d.PrepareRemove(d.List().Single(r=>r.App=="ird-test-63ac.exe"));
 if(before!=string.Join("\n",d.List()))throw new Exception("List changed");
 }
 using(var d=new Driver())if(before!=string.Join("\n",d.List()))throw new Exception("List changed");
 var ui=new ReplayWindow();
 const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
 typeof(ReplayWindow).GetMethod("RefreshList",flags).Invoke(ui,new object[]{"Test"});
 var filter=(TextBox)typeof(ReplayWindow).GetField("filter",flags).GetValue(ui);
 var count=(TextBlock)typeof(ReplayWindow).GetField("count",flags).GetValue(ui);
 Console.WriteLine(count.Text);
 filter.Text="ird-no-match-63ab";
 if(!count.Text.StartsWith("0 of "))throw new Exception("Search failed");
 filter.Clear();
 ui.Measure(new System.Windows.Size(800,600));
 ui.Arrange(new System.Windows.Rect(0,0,800,600));
 Console.WriteLine("OK - session discarded and UI verified");
 }catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}
 }
}

