using System;


namespace SistemaB
{
    public class Usuario
    {
        public UInt64 Id { get; set; }
        public String Nome { get; set; }
        public Credencial Credencial { get; set; }
    }
}
