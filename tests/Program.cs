using NDRBT;
using System.Collections.Generic;
static void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine("PASS "+name); }
var root = new Node(); var middle = new Node(); var leaf = new Node();
root.Attach(middle); middle.Attach(leaf);
Check(leaf.Parent == middle, "parent association");
root.SetData("key", 42);
Check((int)leaf.GetData("key") == 42, "ancestor lookup");
middle.SetData("key", null);
Check(leaf.GetData("key") == null, "null shadows ancestor");
Check(leaf.ClearData("key") && (int)leaf.GetData("key") == 42, "clear nearest owner");
Check(leaf.ClearData("key") && leaf.GetData("key") == null, "clear ancestor");
Check(!leaf.ClearData("missing"), "missing key");
var cycleRejected = false; try { leaf.Attach(root); } catch (InvalidOperationException) { cycleRejected = true; }
Check(cycleRejected, "cycle rejected");
var seq = new Sequence(new List<Node>{new Stub(ENodeState.SUCCESS),new Stub(ENodeState.FAILURE)});
Check(seq.Evaluate() == ENodeState.FAILURE, "sequence fails on failing child");
var selector = new Selector(new List<Node>{new Stub(ENodeState.FAILURE),new Stub(ENodeState.SUCCESS)});
Check(selector.Evaluate() == ENodeState.SUCCESS, "selector falls through failure");
Check(new Sequence().Evaluate() == ENodeState.SUCCESS, "empty sequence");
Check(new Selector().Evaluate() == ENodeState.FAILURE, "empty selector");
class Stub : Node { private readonly ENodeState result; public Stub(ENodeState r) => result=r; public override ENodeState Evaluate()=>result; }
