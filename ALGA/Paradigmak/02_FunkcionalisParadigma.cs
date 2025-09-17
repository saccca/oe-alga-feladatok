using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;

namespace OE.ALGA.Paradigmak
{
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        public Func<T, bool> BejaroFeltetel { get; set; }
        
        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

        public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, BejaroFeltetel);
        }

        public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T>
        {
            T[] tarolo;
            int n;
            int aktualisIndex = -1;
            Func<T, bool> bejaroFeltetel;

            public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> feltetel)
            {
                this.tarolo = tarolo;
                this.n = n;
                bejaroFeltetel = feltetel;
            }

            public T Current
            {
                get { return tarolo[aktualisIndex]; }
            }

            object IEnumerator.Current => throw new NotImplementedException();

            public void Dispose()
            {
                throw new NotImplementedException();
            }

            public bool MoveNext()
            {
                if (bejaroFeltetel(tarolo[aktualisIndex]))
                {
                    aktualisIndex++;
                    return true;
                }
                else
                {
                    aktualisIndex++;
                    return false;
                }
            }

            public void Reset()
            {
                aktualisIndex = -1;
            }
        }
    }

}
