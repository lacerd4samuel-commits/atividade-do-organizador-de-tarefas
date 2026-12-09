using System;
using System.Text;

namespace OrganizadorTarefas
{
    public abstract class Tarefa
    {
        private string descricao = string.Empty;
        private bool concluida;

        public string Descricao
        {
            get { return descricao; }
            set { descricao = value ?? string.Empty; }
        }

        public bool Concluida
        {
            get { return concluida; }
            set { concluida = value; }
        }

        public Tarefa(string descricao)
        {
            Descricao = descricao;
            Concluida = false;
        }

        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        public virtual void ExibirDados()
        {
            string status = Concluida ? "Concluída" : "Pendente";
            Console.WriteLine($"Descrição: {Descricao} | Status: {status}");
        }
    }

    public class TarefaPessoal : Tarefa
    {
        private string categoria = string.Empty;

        public string Categoria
        {
            get { return categoria; }
            set { categoria = value ?? string.Empty; }
        }

        public TarefaPessoal(string descricao, string categoria) : base(descricao)
        {
            Categoria = categoria;
        }

        public override void ExibirDados()
        {
            string status = Concluida ? "Concluída" : "Pendente";
            Console.WriteLine($"[Pessoal] Descrição: {Descricao} | Categoria: {Categoria} | Status: {status}");
        }
    }

    public class TarefaEscolar : Tarefa
    {
        private string materia = string.Empty;
        private DateTime dataEntrega;

        public string Materia
        {
            get { return materia; }
            set { materia = value ?? string.Empty; }
        }

        public DateTime DataEntrega
        {
            get { return dataEntrega; }
            set { dataEntrega = value; }
        }

        public TarefaEscolar(string descricao, string materia, DateTime dataEntrega) : base(descricao)
        {
            Materia = materia;
            DataEntrega = dataEntrega;
        }

        public override void ExibirDados()
        {
            string status = Concluida ? "Concluída" : "Pendente";
            Console.WriteLine($"[Escolar] Descrição: {Descricao} | Matéria: {Materia} | Entrega: {DataEntrega:dd/MM/yyyy} | Status: {status}");
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Tarefa tarefa1 = new TarefaPessoal("Comprar material de pintura", "Lazer");
            Tarefa tarefa2 = new TarefaEscolar("Projeto de História", "História", new DateTime(2026, 6, 20));

            Console.WriteLine("=== EXIBIÇÃO INICIAL ===");
            tarefa1.ExibirDados();
            tarefa2.ExibirDados();

            tarefa1.MarcarComoConcluida();

            Console.WriteLine("\n=== APÓS CONCLUIR ===");
            tarefa1.ExibirDados();
            tarefa2.ExibirDados();
        }
    }
}