using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class TombVerem<T> : Verem<T>
    {
        T[] E;
        int n;
        public TombVerem(int meret)
        {
            E = new T[meret];
        }

        public bool Ures { get { return n == 0; } }

        

        public T Felso()
        {
            if (!Ures)
            {
                return E[n - 1];
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public void Verembe(T ertek)
        {
            if (n < E.Length)
            {
                E[n] = ertek;
                n++;
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Verembol()
        {
            if (!Ures)
            {
                n--;
                return E[n];
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }
    }
    public class TombSor<T> : Sor<T>
    {
        T[] E;
        int e = 0;
        int u = 0;
        int n = 0;

        public TombSor(int meret)
        {
            E = new T[meret];
        }
        public bool Ures { get { return n == 0; } }

        public T Elso()
        {
            throw new NotImplementedException();
        }

        public void Sorba(T ertek)
        {
            if (n<E.Length)
            {
                n++;
                u = E.Length;
                E[u] = ertek;
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            throw new NotImplementedException();
        }
    }
}
