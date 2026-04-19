using BankAccountNS;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace BankTest
{
    [TestClass]
    public class TestJugador
    {
        [TestMethod]
        public void CrearJugador_NombreCorrecto()
        {
            Jugador j = new Jugador("Ash");
            Assert.AreEqual("Ash", j.GetNombre());
        }

        [TestMethod]
        public void AnyadirOro_IncrementaCorrectamente()
        {
            Jugador j = new Jugador("Ash");
            j.anyadirOro(50);
            Assert.AreEqual(50, j.GetOro());
        }

        [TestMethod]
        public void QuitarOro_ReduceCorrectamente() // no sé si es error de la práctica pero como no tenemos la función QuitarVida en la clase Jugador y en el test
                                                    // dice "quitar vida" , he comprobado QuitarOro.
        {
            Jugador j = new Jugador("Ash");
            j.anyadirOro(100);
            j.quitarOro(50);
            Assert.AreEqual(50, j.GetOro());
        }

        [TestMethod]
        public void NPC_InicialmenteFalse()
        {
            Jugador j = new Jugador("Ash");
            Assert.IsFalse(j.GetNpc());
        }

        [TestMethod]
        public void AsignarNPC_PasaATrue()
        {
            Jugador j = new Jugador("Ash");
            j.asignarNPC();
            Assert.IsTrue(j.GetNpc());
        }

        [TestMethod]
        public void AsignarYDesasignarNPC_VuelveAFalse()
        {
            Jugador j = new Jugador("Ash");
            j.asignarNPC();
            j.desasignarNPC();
            Assert.IsFalse(j.GetNpc());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarOro_MayorQueDisponible_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.quitarOro(50);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarResistencia_Invalida_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.quitarResistencia();
            j.quitarResistencia();
            j.quitarResistencia();
            j.quitarResistencia();
            j.quitarResistencia();
            j.quitarResistencia();
        }

        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CambiarNombre_Null_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.cambiarNombre(null);
        }

        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CrearJugador_Null_LanzaExcepcion()
        {
            Jugador j = new Jugador(null);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void AnyadirResistencia_SiendoNPC_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.asignarNPC();
            j.anyadirResistencia();
        }
    }
}