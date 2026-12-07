using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UIT.CU_SubastarLibros
{
    public class UCSubastarLibros_UIT : UC_UIT
    {
        private ListLibrosParaSubastar_PO listLibros;

        // Datos de libros con Stock > 0 según SeedData.cs (ordenados por Título)
        private const string libroTitulo1 = "Dune";
        private const string libroAutor1 = "Frank Herbert";
        private const string libroEditorial1 = "Ediciones Nova";
        private const string libroTipo1 = "Tapa Blanda";

        private const string libroTitulo2 = "El Resplandor";
        private const string libroAutor2 = "Stephen King";
        private const string libroEditorial2 = "Alianza Editorial";
        private const string libroTipo2 = "Tapa Blanda";

        private const string libroTitulo3 = "El Señor de los Anillos";
        private const string libroAutor3 = "J.R.R. Tolkien";
        private const string libroEditorial3 = "Minotauro";
        private const string libroTipo3 = "Edición Tapa Dura";

        private const string libroTitulo4 = "Los Pilares de la Tierra";
        private const string libroAutor4 = "Ken Follett";
        private const string libroEditorial4 = "Plaza & Janés";
        private const string libroTipo4 = "Edición de Bolsillo";

        public UCSubastarLibros_UIT(ITestOutputHelper output) : base(output)
        {
            Initial_step_opening_the_web_page();
            listLibros = new ListLibrosParaSubastar_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            // Pon aquí un usuario válido que exista en la BD de AppForSEII.Web
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void InitialStepsForSubastarLibros_UIT()
        {
            Precondition_perform_login();
            listLibros.WaitForBeingVisible(By.Id("CreateSubasta"));
            _driver.FindElement(By.Id("CreateSubasta")).Click();
        }

        // Paso 2: Mostrar todos los libros disponibles (stock > 0) sin filtros
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_1_MostrarLibrosDisponiblesParaSubastar()
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroAutor1, libroEditorial1, libroTipo1 },
                new string[] { libroTitulo2, libroAutor2, libroEditorial2, libroTipo2 },
                new string[] { libroTitulo3, libroAutor3, libroEditorial3, libroTipo3 },
                new string[] { libroTitulo4, libroAutor4, libroEditorial4, libroTipo4 }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // Flujo Alternativo 1: Filtrar libros por título y/o editorial
        [Theory]
        [InlineData(libroTitulo1, libroAutor1, libroEditorial1, libroTipo1, "Dune", "")]
        [InlineData(libroTitulo3, libroAutor3, libroEditorial3, libroTipo3, "", libroEditorial3)]
        [InlineData(libroTitulo2, libroAutor2, libroEditorial2, libroTipo2, "Resplandor", libroEditorial2)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_2_3_4_AF1_FiltrarPorTituloYEditorial(
            string titulo, string autor, string editorial, string tipoLibro,
            string filterTitulo, string filterEditorial)
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { titulo, autor, editorial, tipoLibro }
            };

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros(filterTitulo, filterEditorial);

            // Assert
            Assert.True(listLibros.CheckListOfLibros(expectedLibros));
        }

        // Paso 3 y Flujo Alternativo 3: Añadir libros y eliminar uno del carrito actualizando el total
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_5_AF3_ModificarCarritoSubasta()
        {
            // Arrange (cada libro se añade inicialmente con 10 € en ListLibrosParaSubastar.razor)
            string expectedTotal = "10";

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1, libroTitulo3 });
            listLibros.ModificarCarritoSubasta(libroTitulo3);

            // Assert
            Assert.True(listLibros.CheckCarritoSubasta(expectedTotal),
                $"El total del carrito debería ser {expectedTotal} € tras quitar {libroTitulo3}");
        }

        // Flujo Alternativo 4: Sin libros seleccionados no se puede continuar (botón Pujar deshabilitado/oculto)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_6_AF4_BotonPujarNoDisponibleSinLibros()
        {
            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");
            listLibros.SelectLibros(new List<string> { libroTitulo1 });
            listLibros.ModificarCarritoSubasta(libroTitulo1);

            // Assert
            Assert.True(listLibros.CheckPujarButtonDisabled(),
                "El botón Pujar debería estar deshabilitado/oculto si no hay libros seleccionados");
        }

        // Flujo Alternativo 0: No hay libros disponibles para subastar (stock = 0)
        [Fact(Skip = "Primero cambia el stock de todos los libros a 0 usando el script dbo.Libro.Stock0.sql")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_7_AF0_NoHayLibrosDisponiblesParaSubastar()
        {
            // Arrange
            var expectedMessage = "No hay libros disponibles para subastar.";

            // Act
            InitialStepsForSubastarLibros_UIT();
            listLibros.FilterLibros("", "");

            // Assert
            Assert.True(listLibros.CheckMessageErrorNotAvailableLibros(expectedMessage),
                "Debería mostrarse el aviso de que no hay libros disponibles para subastar");
        }
    }
}