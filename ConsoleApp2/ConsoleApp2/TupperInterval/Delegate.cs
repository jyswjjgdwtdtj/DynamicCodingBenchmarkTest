namespace ConsoleApp2.TupperInterval;
public delegate (bool,bool) TupperIntervalHandler<T>(T x,T y) where T:IInterval;