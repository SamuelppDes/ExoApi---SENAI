using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExoApi.Models
{
    // Mapeia para a tabela de usuários no MySQL
    [Table("tb_usuarios")]
    public class Usuario
    {
        // Define a Chave Primária
        [Key]
        [Column("cd_usuario")]
        public int Id { get; set; }

        // Mapeia a coluna de e-mail
        [Column("ds_email")]
        public string Email { get; set; }

        // Mapeia a coluna de senha
        [Column("ds_senha")]
        public string Senha { get; set; }
    }
}