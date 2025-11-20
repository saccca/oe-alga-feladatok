using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class Kupac<T>
    {
        protected T[] E;                        //kupac elemei
        protected int n;                        //tömben lévő elemek közül első hány elem a kupac része
        protected Func<T, T, bool> nagyobb;     //kettő T közül első nagyobbb prioritású-e mint a második érték

        public Kupac(T[] e, int n, Func<T, T, bool> nagyobb)
        {
            E = e;
            this.n = n;
            this.nagyobb = nagyobb;
        }

        public static int Bal(int i)
        {
            return i * 2;
        }

    }

    public class KupacRendezes<T> : Kupac<T> where T : IComparable
    {
        public KupacRendezes(T[] E) : base(E,E.Length,(x,y) => x.CompareTo(y) > 0)
        {

        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public KupacPrioritasosSor(int meret, Func<T,T,bool> nagyobb) : base(new T[meret], 0, nagyobb)
        {

        }
    }
}