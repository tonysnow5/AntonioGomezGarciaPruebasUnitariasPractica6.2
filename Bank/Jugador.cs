using System;

namespace BankAccountNS
{
    public class Jugador
    {
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        // Constructor por defecto
        public Jugador()
        {
        }

        // Constructor con nombre
        public Jugador(string nombre)
        {
            if (nombre == null)
                throw new NullReferenceException();

            this.nombre = nombre;
            vida = 100;
            oro = 0;
            npc = false;
            resistencia = 50;
        }

        // Getters
        public string GetNombre() => nombre;
        public int GetVida() => vida;
        public double GetOro() => oro;
        public bool GetNpc() => npc;
        public int GetResistencia() => resistencia;

        // Métodos

        public void cambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
                throw new NullReferenceException();

            nombre = nuevoNombre;
        }

        public void anyadirOro(int cantidad)
        {
            oro += cantidad;
        }

        public void quitarOro(int cantidad)
        {
            if (cantidad > oro)
                throw new ArgumentOutOfRangeException();

            oro -= cantidad;
        }

        public void asignarNPC()
        {
            npc = true;
        }

        public void desasignarNPC()
        {
            npc = false;
        }

        public void anyadirResistencia()
        {
            if (npc)
                throw new Exception("Error de resistencia, este personaje es un npc");

            resistencia += 10;
        }

        public void quitarResistencia()
        {
            if (resistencia <= 0)
                throw new ArgumentOutOfRangeException();

            resistencia -= 10;
        }
    }
}
