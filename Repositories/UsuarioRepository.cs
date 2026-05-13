using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExoApi.Contexts;
using ExoApi.Models;

namespace ExoApi.Repositories
{
    public class UsuarioRepository
    {
        private readonly ExoContext _context;

        public UsuarioRepository(ExoContext context)
        {
            _context = context;
        }

        // Método para listar todos os usuários (R - Read)
        public IEnumerable<Usuario> Listar()
        {
            return _context.Usuarios;
        }

        // Método para criar um novo usuário (C - Create)
        public void Cadastrar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        }

        // Método para buscar um usuário específico pelo ID (R - Read)
        public Usuario BuscaPorId(int id)
        {
            return _context.Usuarios.Find(id);
        }

        // Método para atualizar um usuário (U - Update)
        public void Atualizar(int id, Usuario usuario)
        {
            Usuario usuarioBuscado = _context.Usuarios.Find(id);

            if (usuarioBuscado != null)
            {
                usuarioBuscado.Email = usuario.Email;
                usuarioBuscado.Senha = usuario.Senha;
            }

            _context.Usuarios.Update(usuarioBuscado);
            _context.SaveChanges();
        }

        // Método para excluir um usuário (D - Delete)
        public void Deletar(int id)
        {
            Usuario usuarioBuscado = _context.Usuarios.Find(id);
            _context.Usuarios.Remove(usuarioBuscado);
            _context.SaveChanges();
        }

        // Método extra que será fundamental na próxima atividade (Login/Autenticação)
        public Usuario Login(string email, string senha)
        {
            // Busca o primeiro usuário que tenha exatamente o e-mail E a senha informados
            return _context.Usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }
    }
}