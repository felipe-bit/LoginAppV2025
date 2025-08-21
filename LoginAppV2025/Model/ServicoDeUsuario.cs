// Services/ServicoDeUsuario.cs
using LoginAppV2025.Model;
using System.Text.Json;

namespace LoginAppV2025.Services
{
    public static class ServicoDeUsuario
    {
        // A chave sob a qual a lista de usuários será salva no Preferences.
        private const string ChaveListaUsuarios = "lista_usuarios";

        // Método para obter a lista de todos os usuários salvos.
        private static List<Usuario> GetTodosUsuarios()
        {
            // Pega a string JSON do Preferences.
            var listaUsuariosJson = Preferences.Get(ChaveListaUsuarios, string.Empty);

            if (string.IsNullOrEmpty(listaUsuariosJson))
            {
                // Se não houver nada salvo, retorna uma nova lista vazia.
                return new List<Usuario>();
            }

            // Converte a string JSON de volta para uma lista de objetos Usuario.
            return JsonSerializer.Deserialize<List<Usuario>>(listaUsuariosJson);
        }

        // Método para salvar a lista de usuários no Preferences.
        private static void SalvarListaUsuarios(List<Usuario> usuarios)
        {
            // Converte a lista de objetos para uma string JSON.
            var listaUsuariosJson = JsonSerializer.Serialize(usuarios);
            // Salva a string JSON no Preferences.
            Preferences.Set(ChaveListaUsuarios, listaUsuariosJson);
        }

        // Método público para cadastrar um novo usuário.
        public static bool CadastrarUsuario(Usuario novoUsuario)
        {
            var usuarios = GetTodosUsuarios();

            // Verifica se o e-mail já existe (ignorando maiúsculas/minúsculas).
            if (usuarios.Any(u => u.Email.Equals(novoUsuario.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return false; // Retorna falso se o e-mail já estiver em uso.
            }

            usuarios.Add(novoUsuario);
            SalvarListaUsuarios(usuarios);
            return true; // Retorna verdadeiro se o cadastro for bem-sucedido.
        }

        // Método público para encontrar um usuário pelo seu e-mail.
        public static Usuario EncontrarUsuarioPorEmail(string email)
        {
            var usuarios = GetTodosUsuarios();
            // Retorna o usuário encontrado ou null se não encontrar.
            return usuarios.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        // Método público para atualizar a senha de um usuário.
        public static bool AtualizarSenha(string email, string novaSenha)
        {
            var usuarios = GetTodosUsuarios();
            var usuarioParaAtualizar = usuarios.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (usuarioParaAtualizar == null)
            {
                return false; // Usuário não encontrado.
            }

            usuarioParaAtualizar.Senha = novaSenha;
            SalvarListaUsuarios(usuarios);
            return true; // Senha atualizada com sucesso.
        }
    }
}