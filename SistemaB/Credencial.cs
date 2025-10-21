using System;

namespace SistemaB
{
    public class Credencial
    {
        public Credencial()
        {
            Administrador = false;
        }
        public UInt64 Id { get; set; }
        public String Usuario { get; set; }
        public String Senha { get; set; }
        public Boolean Administrador { get; set; }
        public Usuario UsuarioConectado { get; set; }
    }
}
