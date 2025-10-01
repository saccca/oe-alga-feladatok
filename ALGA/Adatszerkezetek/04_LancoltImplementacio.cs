using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class LancElem<T>
    {
        public T tart;
        public LancElem<T> kov;

        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    public class LancoltVerem<T> : Verem<T>
    {
        public LancElem<T>? fej;

        public LancoltVerem(LancElem<T>? fej = null)
        {
            this.fej = fej;
        }

        public bool Ures 
        {
            get 
            {
                return fej == null;
            } 
        }
      
        public T Felso()
        {
            if (fej!=null)
            {
                return fej.tart;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public void Verembe(T ertek)
        {
            LancElem<T> uj = new LancElem<T> (ertek, fej );
            fej = uj;
        }

        public T Verembol()
        {
            if (fej == null)
            {
                throw new NincsElemKivetel();
            }
            else
            {
                T ertek = fej.tart;
                var q = fej;
                fej = fej.kov;
                return ertek;
            }
        }
    }
    public class LancoltSor<T> : Sor<T>
    {
        public LancElem<T>? fej;
        public LancElem<T>? vege;

        public LancoltSor(LancElem<T>? fej = null, LancElem<T>? vege = null)
        {
            this.fej = fej;
            this.vege = vege;
        }

        public bool Ures
        {
            get { return fej == null; }
        }

        public T Elso()
        {
            if (fej!=null)
            {
                return fej.tart;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);
            if (vege != null)
            {
                vege.kov = uj;
            }
            else
            {
                fej = uj;
            }
            vege = uj;
        }

        public T Sorbol()
        {
            if (fej != null)
            {
                T ertek = fej.tart;
                var q = fej;
                fej = fej.kov;
                if (fej == null)
                {
                    vege = null;
                }
                return ertek;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }
    }
    public class LancoltLista<T> : Lista<T>
    {

        public int Elemszam => throw new NotImplementedException();

        public void Bejar(Action<T> muvelet)
        {
            throw new NotImplementedException();
        }

        public void Beszur(int index, T ertek)
        {
            throw new NotImplementedException();
        }

        public void Hozzafuz(T ertek)
        {
            throw new NotImplementedException();
        }

        public T Kiolvas(int index)
        {
            throw new NotImplementedException();
        }

        public void Modosit(int index, T ertek)
        {
            throw new NotImplementedException();
        }

        public void Torol(T ertek)
        {
            throw new NotImplementedException();
        }
    }
}