using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Ativ01
{
    internal class Colecoes<T>
    {
        public List<T> aLista;

        public Colecoes()
        {
            aLista = new List<T>();

        }
        public virtual void Inserir(T item)
        {
            aLista.Add(item);
        }
        public virtual void Excluir(T item)
        {
            aLista.Remove(item);
        }
        public virtual int Buscar (T item)
        {
            return aLista.IndexOf(item);
        }
        public virtual T Acessar(int ind)
        {
            if (ind >= 0 && ind < aLista.Count)
            {
                return aLista[ind];
            }
            throw new ArgumentOutOfRangeException("Indice fora do intervalo da Lista");
        }
        public virtual void Atualizar(int ind, T item)
        {
            if (ind >= 0 && ind < aLista.Count)
                aLista[ind] = item;
            else
                throw new ArgumentOutOfRangeException("Indice fora do intervalo da Lista");
        }

        public virtual int Tamanho()
        {
            return aLista.Count;
        }
        public virtual void Imprimir()
        {
            foreach (var item in aLista)
                Console.WriteLine(item);
        }
        public virtual void Ordenar()
        {
            aLista.Sort();
        }
    }
}
