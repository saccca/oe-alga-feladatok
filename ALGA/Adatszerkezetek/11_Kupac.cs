using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace OE.ALGA.Adatszerkezetek
{
    public class Kupac<T>
    {
        protected T[] E;                                 //kupac elemei
        protected int n;                                 //tömben lévő elemek közül első hány elem a kupac része
        protected Func<T, T, bool> nagyobbPrioritas;     //kettő T közül első nagyobbb prioritású-e mint a második érték

        public Kupac(T[] e, int n, Func<T, T, bool> nagyobb)
        {
            E = e;
            this.n = n;
            this.nagyobbPrioritas = nagyobb;
            KupacotEpit();
        }

        public static int Bal(int i)
        {
            return i * 2 + 1;
        }

        public static int Jobb(int i)
        {
            return i * 2 + 2;
        }
        public static int Szulo(int i)
        {
            return (i - 1) / 2;
        }

        protected void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max = i;
            if (b < n && nagyobbPrioritas(E[b], E[i]))
            {
                max = b;
            }
            
            if (j < n && nagyobbPrioritas(E[j], E[max]))
            {
                max = j;
            }
            if (max != i)
            {
                T temp = E[i];          //E[i] és E[max] csere
                E[i] = E[max];
                E[max] = temp;
                Kupacol(max);
            }

        }

        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Kupacol(i);
            }
        }

    }

    public class KupacRendezes<T> : Kupac<T> where T : IComparable
    {
        public KupacRendezes(T[] E) : base(E, E.Length, (x, y) => x.CompareTo(y) > 0)
        {

        }

        public void Rendezes()
        {
            for (int i = n - 1; i > 0; i--)
            {
                T temp = E[0];
                E[0] = E[i];
                E[i] = temp;
                n--;
                Kupacol(0);
            }
        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas) : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        private void KulcsotFelvisz(int i)
        {
            int sz = Szulo(i);
            if (sz >= 0 && nagyobbPrioritas(E[i], E[sz]))
            {
                T temp = E[sz];
                E[sz] = E[i];
                E[i] = temp;
                KulcsotFelvisz(sz);
            }
        }

        public bool Ures
        {
            get
            {
                return n == 0;
            }
        }

        public T Elso()
        {
            if (!Ures)
            {
                return E[0];
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public void Frissit(T elem)
        {
            int i = 0;
            while (i <= n && !(E[i].Equals(elem)))
            {
                i++;
            }
            if (i<n)
            {
                KulcsotFelvisz(i);
                Kupacol(i);
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public void Sorba(T ertek)
        {
            if (n < E.Length)
            {
                E[n] = ertek;
                n++;
                KulcsotFelvisz(n - 1);
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                T max = E[0];
                E[0] = E[n - 1];
                n--;
                Kupacol(0);
                return max;
            }
        }
    }
}