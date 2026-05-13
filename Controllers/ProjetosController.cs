using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExoApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using ExoApi.Models;

namespace ExoApi.Controllers
{
    // Define como as pessoas vão acessar este controlador pela internet.
    // O "[controller]" será substituído pelo nome da classe sem a palavra Controller.
    // Ou seja, a rota ficará: http://localhost:PORTA/api/projetos
    [Route("api/[controller]")]
    
    // Avisa que esta classe é um Controlador focado em API (trabalhando com JSON).
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        // Variável que guarda o nosso Repositório.
        private readonly ProjetoRepository _projetoRepository;

        // O Controlador pede o Repositório emprestado quando é iniciado.
        public ProjetosController(ProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        // O [HttpGet] avisa que este método será ativado quando alguém acessar a rota no navegador.
        [HttpGet]
        // O IActionResult permite retornar resultados no formato padrão da web (como erros 404 ou sucesso 200).
        public IActionResult Listar()
        {
            // Retorna o status 200 (Ok) junto com a coleção de projetos que vieram do banco de dados.
            return Ok(_projetoRepository.Listar());
        }

        // --- CÓDIGO DA ATIVIDADE 4 ---

        // [HttpPost] significa que este método vai RECEBER dados (geralmente de um formulário ou JSON)
        [HttpPost]
        public IActionResult Cadastrar(Projeto projeto)
        {
            // Aciona o método Cadastrar do Repositório
            _projetoRepository.Cadastrar(projeto);
            // StatusCode 201 significa "Created" (Criado com sucesso)
            return StatusCode(201);
        }

        // [HttpGet("{id}")] significa que a URL precisará de um número no final. Ex: /api/projetos/1
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            Projeto projeto = _projetoRepository.BuscarPorId(id);
            
            // Se o ID não existir no banco, retorna o erro 404 (Não Encontrado)
            if (projeto == null)
            {
                return NotFound();
            }
            // Se encontrar, retorna o status 200 (Ok) junto com o projeto
            return Ok(projeto);
        }

        // [HttpPut("{id}")] é o verbo HTTP padrão para atualizações. Também exige o ID na URL.
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Projeto projeto)
        {
            _projetoRepository.Atualizar(id, projeto);
            // StatusCode 204 significa "No Content" (Deu certo, mas não tenho texto para te devolver)
            return StatusCode(204);
        }

        // [HttpDelete("{id}")] é o verbo HTTP para exclusão.
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            try
            {
                _projetoRepository.Deletar(id);
                return StatusCode(204); // Deletado com sucesso
            }
            catch (Exception)
            {
                // Se der algum erro (ex: tentar deletar algo que tem dependências), retorna 400
                return BadRequest(); 
            }
        }
    }
}