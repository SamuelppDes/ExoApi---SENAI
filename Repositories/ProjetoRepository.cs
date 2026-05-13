using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExoApi.Contexts;
using ExoApi.Models;

namespace ExoApi.Repositories
{
    public class ProjetoRepository
    {
        // Variável privada que vai guardar o nosso Contexto (nossa ponte com o banco).
        // A palavra "readonly" significa que, após ser criada, essa ponte não pode ser alterada.
        private readonly ExoContext _context;

        // Quando o Repositório for chamado, ele pedirá o Contexto emprestado (Injeção de Dependência).
        public ProjetoRepository(ExoContext context)
        {
            _context = context;
        }

        // Método que busca e retorna todos os projetos salvos no banco de dados.
        // Usamos IEnumerable porque ele é excelente e leve para apenas "ler" uma coleção de dados,
        // sem precisar forçar a criação de recursos extras na memória.
        public IEnumerable<Projeto> Listar()
        {
            // Pega a "gaveta" de Projetos do contexto e devolve para quem pediu.
            return _context.Projetos;
        }

        // --- CODIGO DA ATIVIDADE 4 ---

        // Método para criar um novo projeto (C - Create)
        public void Cadastrar(Projeto projeto)
        {
            // O Add prepara o projeto para ser inserido na "gaveta" do banco de dados
            _context.Projetos.Add(projeto);
            // O SaveChanges é o "commit", ele efetiva a gravação no MySQL
            _context.SaveChanges();
        }

        // Método para buscar apenas um projeto pelo seu ID específico (R - Read)
        public Projeto BuscarPorId(int id)
        {
            // O Find procura na tabela o registro que tem a Chave Primária igual ao id informado
            return _context.Projetos.Find(id);
        }

        // Método para atualizar um projeto existente (U - Update)
        public void Atualizar(int id, Projeto projeto)
        {
            // Primeiro, buscamos o projeto original no banco para saber se ele existe
            Projeto projetoBuscado = _context.Projetos.Find(id);

            // Se ele for encontrado (diferente de nulo), alteramos seus dados
            if (projetoBuscado != null)
            {
                projetoBuscado.NomeDoProjeto = projeto.NomeDoProjeto;
                projetoBuscado.Area = projeto.Area;
                projetoBuscado.Status = projeto.Status;
            }

            // O Update avisa o banco que este registro sofreu alterações
            _context.Projetos.Update(projetoBuscado);
            _context.SaveChanges();
        }

        // Método para excluir um projeto (D - Delete)
        public void Deletar(int id)
        {
            // Buscamos o projeto que queremos apagar
            Projeto projetoBuscado = _context.Projetos.Find(id);
            
            // O Remove retira o registro da nossa "gaveta"
            _context.Projetos.Remove(projetoBuscado);
            _context.SaveChanges();
        }
    }
}