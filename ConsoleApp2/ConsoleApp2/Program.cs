using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running; 
using ConsoleApp2.TupperInterval;
using ConsoleApp2.TupperInterval.Compiler;
using System;
namespace ConsoleApp2;

public class Program
{
    public static TupperIntervalHandler<IntervalSet> Set1, Set2;

    static Program()
    {
        Set1=Compiler.Compile<IntervalSet>("(Tan(y)+Sin(x))/2+x+y=Min(x,y)*2%(x*y)", typeof(IntervalSetMath));
         
        Set2 = (x, y) =>
        {
            return ((IntervalSetMath.Tan(y)+IntervalSetMath.Sin(x))/2+x+y)==(IntervalSetMath.Min(x,y)*new IntervalSet(2)%(x*y));
        };
        rnd=new Random();
    }
    public static void Main(string[] args)
    {
        var res=BenchmarkRunner.Run<Program>();
    }
    public static Random rnd;

    [Benchmark]
    public void Run1()
    {
        double val=rnd.NextDouble();
        Set1(new IntervalSet(val), new IntervalSet(val));
    }
    [Benchmark]
    public void Run2()
    {
        double val=rnd.NextDouble();
        Set2(new IntervalSet(val), new IntervalSet(val));
    }
}

