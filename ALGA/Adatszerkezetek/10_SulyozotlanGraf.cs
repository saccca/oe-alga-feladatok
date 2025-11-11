using System;
using System.Collections.Specialized;

namespace OE.ALGA.Adatszerkezetek
{
    public class EgeszGrafEl : GrafEl<int>, IComparable
    {
        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        public int Honnan { get; }

        public int Hova { get; }

        public virtual int CompareTo(object? obj)
        {
            if (obj != null && obj is EgeszGrafEl b)
            {
                if (Honnan!=b.Honnan)
                {
                    return Honnan.CompareTo(b.Honnan);
                }
                else
                {
                    return Hova.CompareTo(b.Hova);
                }
            }
            else { throw new InvalidOperationException(); }
        }
    }


    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        int n;          //csúcsok száma
        bool[,] M;      //csúcsmátrix

        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            M = new bool[n,n];      //n x n méretű hamis értékeket tartalmazó tömb
        }

        public int CsucsokSzama 
        { 
            get 
            { 
                return n;
            } 
        }

        public int ElekSzama
        {
            get
            {
                var count = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j]) { count++; }
                    }
                }
                return count;
            }
        }

        public Halmaz<int> Csucsok
        {
            get
            {
                Halmaz<int> csucsok = new FaHalmaz<int>();
                for (int cs = 0; cs < n; cs++)
                {
                    csucsok.Beszur(cs);                
                }
                return csucsok;
            }
        }

        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                Halmaz<EgeszGrafEl> elek = new FaHalmaz<EgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            var egeszgrafel = new EgeszGrafEl(i, j);
                            elek.Beszur(egeszgrafel);
                        }
                    }
                }
                return elek;
            }
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedai = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (M[csucs, i])
                {
                    szomszedai.Beszur(i);
                }
            }
            return szomszedai;
        }

        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];
        }
    }

    public static class GrafBejarasok
    {
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable
        {
            Sor<V> S = new LancoltSor<V>();
            Halmaz<V> F = new FaHalmaz<V>();

            S.Sorba(start);
            F.Beszur(start);        //startból kezdődjenek


            while (!S.Ures)
            {
                V k = S.Sorbol();
                muvelet(k);

                var gszomsz = g.Szomszedai(k);
                
                gszomsz.Bejar(x =>
                {
                    if (!F.Eleme(x))
                    {
                        S.Sorba(x);
                        F.Beszur(x);
                    }
                });    
            }
            return F;
        }

        public static void MelysegiBejarasRekurzio<V,E>(Graf<V,E> g, V k, Halmaz<V> F, Action<V> muvelet)
        {
            F.Beszur(k);
            muvelet(k);
            var gszomsz = g.Szomszedai(k);

            gszomsz.Bejar(x =>
            {
                if (!F.Eleme(x))
                {
                    MelysegiBejarasRekurzio(g,x,F,muvelet);
                }
            });
        }

        public static Halmaz<V> MelysegiBejaras<V,E>(Graf<V,E> g, V start, Action<V> muvelet) where V : IComparable
        {
            Halmaz<V> F = new FaHalmaz<V>();
            MelysegiBejarasRekurzio(g,start,F,muvelet);
            return F;
        }
    }
}