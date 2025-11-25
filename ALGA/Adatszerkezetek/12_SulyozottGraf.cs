using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace OE.ALGA.Adatszerkezetek
{
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public float Suly { get; }
        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        int n;
        float[,] M;

        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            M = new float[n,n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;            //NaN = nem tekintjük számnak, nem egy értelmes szám
                }
            }
        }

        public int CsucsokSzama{ get { return n; }}

        public int ElekSzama
        {
            get
            {
                var count = 0;
                for (int i = 0; i < M.GetLength(0); i++)
                {
                    for (int j = 0; j < M.GetLength(1); j++)
                    {
                        if (M[i, j] != float.NaN)
                        {
                            count++;
                        }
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
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);              //csúcsok azonosítói 
                }
                return csucsok;
            }
        }

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                Halmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();
                for (int i = 0; i < M.GetLength(0); i++)
                {
                    for (int j = 0; j < M.GetLength(1); j++)
                    {
                        if (!float.IsNaN(M[i,j]))
                        {
                            var sulyoz = new SulyozottEgeszGrafEl(i, j, M[i, j]);
                            elek.Beszur(sulyoz);
                        }
                    }
                }
                return elek;
            }
        }

        public float Suly(int honnan, int hova)
        {
            if (!float.IsNaN(M[honnan, hova]))
            {
                return M[honnan, hova];
            }
            else
            {
                throw new NincsElKivetel();
            }
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            Halmaz<int> szomszedai = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (!float.IsNaN(M[csucs, i]))
                {
                    szomszedai.Beszur(i);
                }
            }
            return szomszedai;
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }
    }

    public class Utkereses
    {
        public static Szotar<V,float> Dijkstra<V,E>(SulyozottGraf<V,E> g, V start)      //a kulcsként megadott csúcshoz milyen hosszú a legrövidebb út a kezdőponttól
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);         //L felső becslést tárol a legrövidebb útról
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);                 //P csúcsonként a legrövidebb talált úthoz tartozó előző csúcsot tárolja
            KupacPrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama,(ez, ennel) => L.Kiolvas(ez) < L.Kiolvas(ennel));  //gráf csúcsait tárolja, L szerint rendezve


            //ciklus ∀ x ∈ g.Csucsok
            g.Csucsok.Bejar(x =>
            {
                L.Beir(x, float.MaxValue);          
                S.Sorba(x);
            });
            L.Beir(start, 0);           //startpontnak a legnagyobb a prioritása, mert megváltoztak a prioritásos sorokban az értékek, ha megváltoztatjuk L-t, akkor frissíteni kell S-t
            S.Frissit(start);           //lehet hogy S-t frissíteni kell

                 
            while (!S.Ures)
            {
                V u = S.Sorbol();
                g.Szomszedai(u).Bejar(x =>
                {
                    if (L.Kiolvas(u) + g.Suly(u,x) < L.Kiolvas(x))          // ha L[u] + g.Súly(u, x) < L[x] akkor
                    {
                        L.Beir(x, L.Kiolvas(u) + g.Suly(u, x));
                        P.Beir(x,u);
                        S.Frissit(x);                                   //lehet, hogy frissíteni kell S-t
                    }
                });
            }
            return L;
        }
    }

    public class FeszitofaKereses
    {
        public static Szotar<V,V> Prim<V,E>(SulyozottGraf<V,E> g, V start) where V : IComparable
        {
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            KupacPrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (ez, ennel) => K.Kiolvas(ez).CompareTo(K.Kiolvas(ennel)) < 0);
            FaHalmaz<V> W = new FaHalmaz<V>();

            g.Csucsok.Bejar(x =>
            {             
                K.Beir(x, float.MaxValue);
                S.Sorba(x);

                W.Beszur(x);
            });
            K.Beir(start, 0);           //K[start] <- 0 
            S.Frissit(start);           //lehet, hogy S-t frissíteni kell
            

            while (!S.Ures) 
            {
                V u = S.Sorbol();
                W.Torol(u);

                g.Szomszedai(u).Bejar(x =>
                {
                    if (W.Eleme(x) && g.Suly(u,x) < K.Kiolvas(x))
                    {
                        K.Beir(x, g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });

            };
            return P;
        }
      

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g) where E : SulyozottGrafEl<V>, IComparable
        {       
            Halmaz<E> A = new FaHalmaz<E>();
            Szotar<V, V> halmaz = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);

            g.Csucsok.Bejar(u =>
            {
                halmaz.Beir(u, u);
            });

            KupacPrioritasosSor<E> S = new KupacPrioritasosSor<E>(g.ElekSzama, (ez, ennel) => ez.Suly.CompareTo(ennel.Suly) < 0);

            g.Elek.Bejar(S.Sorba);

            while (!S.Ures)
            {
                E el = S.Sorbol();

                V u = el.Honnan;
                V v = el.Hova;

                if (!halmaz.Kiolvas(u).Equals(halmaz.Kiolvas(v)))
                {
                    A.Beszur(el);

                    var ahalmazertek = halmaz.Kiolvas(v);
                    var bhalmazertek = halmaz.Kiolvas(u);

                    g.Csucsok.Bejar(x =>
                    {
                        if (halmaz.Kiolvas(x).Equals(ahalmazertek))
                        {
                            halmaz.Beir(x,bhalmazertek);
                        }
                    });
                }
            }
            return A;
        }
    }
}
