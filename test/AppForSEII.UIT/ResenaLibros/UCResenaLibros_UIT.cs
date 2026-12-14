using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ResenaLibros
{
    public class UCResenaLibros_UIT : UC_UIT
    {
        public UCResenaLibros_UIT(ITestOutputHelper output) :base(output) {
            Initial_step_opening_the_web_page();
            listaLibros = new ListLibrosForResena_PO(_driver, _output);
        }

        private const int libroId1 = 1;
        private const string libroTitulo1 = "Dune";
        private const string libroGenero1 = "Ciencia Ficción";
        private const string libroEditorial1 = "Ediciones Nova";
        private const string libroTipo1 = "Tapa Blanda";
        private const string libroAutor1 = "Frank Herbert";
        private const string libroCalif1 = "5";
        private const string libroFecha1 = "01/08/1965";
        private const string libroPrecio1 = "19,99 €";

        private const int libroId2 = 8; 
        private const string libroTitulo2 = "El Médico";
        private const string libroGenero2 = "Novela Histórica";
        private const string libroEditorial2 = "Alianza Editorial";
        private const string libroTipo2 = "Edición de Bolsillo";
        private const string libroAutor2 = "Noah Gordon";
        private const string libroCalif2 = "4";
        private const string libroFecha2 = "07/08/1986";
        private const string libroPrecio2 = "21 €";

        private ListLibrosForResena_PO listaLibros;

        private void Precondition_perform_login() {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }


        private void InitialStepsForResenaLibros_UIT()
        {
            Precondition_perform_login();
            System.Threading.Thread.Sleep(500); //Sirve para esperar y no de error ya que la pagina todavia no se ha cargado
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException), typeof(ElementClickInterceptedException));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            wait.Until(d =>
            {
                var el = d.FindElement(By.Id("CreateResena"));
                if (!el.Displayed || !el.Enabled) return false;
                el.Click();
                return true;
            });
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_01_BasicFlow()  //Este corresponde con el flujo notmal
        {
            //Arrange, establezco los parametros que voy a poner en la reseña (son sus libros, daots...)
            var createResena = new CreateResena_PO(_driver, _output);
            var detailsResena = new DetailsResena_PO(_driver, _output);

            string tituloResena = "Reseña: Mola Dune";
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "peter@uclm.es";
            string telefono = "611223344";

            string calificacion1 = "5";
            string descripcion1 = "Obra maestra de la ciencia ficción.";
            string calificacion2 = "5";
            string descripcion2 = "Muy entretenido e interesante.";

            //Act, hago una simulación de lo que haria el usuario (desde iniciar sesión hasta presionar el boton de acpetar)

            InitialStepsForResenaLibros_UIT();  //simulo que me logeo

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1, libroTitulo2 });  //simulo que selecciono unos determinados libros
            listaLibros.FinalizarResena();   //le doy al boton de finalizar resena

            createResena.LlenarResenaInfo(tituloResena, nombre, apellidos, direccion, telefono);    //Rellena datos del usuario
            createResena.LlenarResenaItems(libroId1, calificacion1, descripcion1);  //Relleno la calificacion y la descripción de los dos libros seleccionados
            createResena.LlenarResenaItems(libroId2, calificacion2, descripcion2);
            createResena.PressPublicarResena();                                     // Le doy al boton de publicar
            createResena.PressOkModalDialog();                                      //Confirmo darle al boton de publicar 

            //Assert, miro por seaprado los detaalles y la lista de libros

            Assert.True(detailsResena.CheckDetallesResena(
                tituloResena,
                $"{nombre} {apellidos}",
                direccion,
                telefono,
                DateTime.Now),
                "Error: los datos generales de la reseña no son los esperados");   //este menasje solo se muestra si falla el assert

            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1, $"{calificacion1} / 5", descripcion1, libroPrecio1 },
                new string[] { libroTitulo2, libroTipo2, libroEditorial2, $"{calificacion2} / 5", descripcion2, libroPrecio2 }
            };

            Assert.True(detailsResena.CheckListaDeLibros(expectedResenaItems),
                "Error: los libros reseñados no son los esperados");
            }


        // COMO NO TENGO UN LIBRO QUE SOLO TENGA EL SOLO UN TIPO DE LIBRO Y GENERO HAGO 3 métodos FACT PARA QUE NO DE ERROR LAS PRUEBAS
        // Equivale al AF0 (filtrar por tipo de libro)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_02_AF0_FilteringByTipoLibro()  // Método con el que filtro por tapa blanda
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroTipo1, libroAutor1, libroCalif1, libroFecha1, libroPrecio1 },
                new string[] { "El Nombre del Viento", "Fantasía Épica", "Plaza & Janés", "Tapa Blanda", "Patrick Rothfuss", "5", "27/03/2007", "25 €" },
                new string[] { "El Resplandor", "Terror Psicológico", "Alianza Editorial", "Tapa Blanda", "Stephen King", "5", "28/01/1977", "18,5 €" }
            };

            // Act
            InitialStepsForResenaLibros_UIT();
            listaLibros.FilterLibros("Tapa Blanda", "");

            // Assert
            Assert.True(listaLibros.CheckListOfLibros(expectedLibros),
                "Error: la lista de libros filtrados por tipo de libro no es la esperada");
        }

        //Equivale al AF0 (filtrar por genero)

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_03_AF0_FilteringByGenero() // Método con el que filtro por género = "Fantasía Épica"
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { "El Nombre del Viento", "Fantasía Épica", "Plaza & Janés", "Tapa Blanda", "Patrick Rothfuss", "5", "27/03/2007", "25 €" },
                new string[] { "El Señor de los Anillos", "Fantasía Épica", "Minotauro", "Edición Tapa Dura", "J.R.R. Tolkien", "5", "29/07/1954", "35,5 €" }
            };

            // Act
            InitialStepsForResenaLibros_UIT();
            listaLibros.FilterLibros("", "Fantasía Épica");

            // Assert
            Assert.True(listaLibros.CheckListOfLibros(expectedLibros),
                "Error: la lista de libros filtrados por género no es la esperada");
        }

        //Equivale a AF0 (Filtrar por tipo de libro y genero)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_04_AF0_FilteringByTipoLibroAndGenero()  // Filtro por el genero y el tipo de libro de dune
        {
            // Arrange
            var expectedLibros = new List<string[]>
            {
                new string[] { libroTitulo1, libroGenero1, libroEditorial1, libroTipo1, libroAutor1, libroCalif1, libroFecha1, libroPrecio1 }
            };

            // Act
            InitialStepsForResenaLibros_UIT();
            listaLibros.FilterLibros(libroTipo1, libroGenero1);

            // Assert
            Assert.True(listaLibros.CheckListOfLibros(expectedLibros),
                "Error: la lista de libros filtrados por tipo de libro y género no es la esperada");
        }

        //Equivale a AF1 (el boton de reseña no esta disponible porque el usuario no a seleccionado libros)

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_05_AF1_FinalizarResenaNotAvailable()
        {
            // Arrange

            // Act
            InitialStepsForResenaLibros_UIT();

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1 });
            listaLibros.ModificarCarrito(libroTitulo1);

            // Assert
            Assert.True(listaLibros.CheckFinalizarResenaNotAvailable(), 
                "Error: el botón de Finalizar Reseña no debería estar disponible con el carrito vacío");  // comprueba que el carrito vuelve a ocultarse y el botón desaparece.
        }

        //Rquivale al AF2 (donde el Cliente modifica libros seleccionados)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_06_AF2_ModifySelectedLibros()
        {
            //Arrange

            //Act
            InitialStepsForResenaLibros_UIT();

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listaLibros.ModificarCarrito(libroTitulo2);

            //Assert
            Assert.True(listaLibros.CheckLibroEnCarrito(libroTitulo1) && !listaLibros.CheckLibroEnCarrito(libroTitulo2));// Compruebo que en el carrito no se encurntren el libro que he quitado
        }

        //Equivale a AF3 (Algun dato obligatorio no esta introducido)
        [Theory]
        [InlineData("", "Peter", "Jackson", "peter@uclm.es", "611223344", "5", "Gran libro", "The Titulo field is required.")]
        [InlineData("Corto", "Peter", "Jackson", "peter@uclm.es", "611223344", "5", "Gran libro", "The field Titulo must be a string with a minimum length of 10 and a maximum length of 20.")]
        [InlineData("Reseña: Mola dune", "", "Jackson", "peter@uclm.es", "611223344", "5", "Gran libro", "The NombreUsuario field is required.")]
        [InlineData("Reseña: Mola dune", "Peter", "", "peter@uclm.es", "611223344", "5", "Gran libro", "The ApellidoUsuario field is required.")]
        [InlineData("Reseña: Mola dune", "Peter", "Jackson", "", "611223344", "5", "Gran libro", "The DireccionUsuario field is required.")]
        [InlineData("Reseña: Mola dune", "Peter", "Jackson", "peter@uclm.es", "611223344", "6", "Gran libro", "The field Calificacion must be between 1 and 5.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_07_08_09_10_11_12_AF3_TestingErrorsMandatoryData(
            string titulo, string nombre, string apellidos, string direccion, string telefono,
            string calificacion, string descripcion, string expectedMessageError)
        {
            //Arrange
            var createResena = new CreateResena_PO(_driver, _output);

            //Act
            InitialStepsForResenaLibros_UIT();

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1 });
            listaLibros.FinalizarResena();

            createResena.LlenarResenaInfo(titulo, nombre, apellidos, direccion, telefono);
            createResena.LlenarResenaItems(libroId1, calificacion, descripcion);
            createResena.PressPublicarResena();

            //Assert
            Assert.True(createResena.CheckValidationError(expectedMessageError),
                $"Error: no se mostró el mensaje de validación esperado: {expectedMessageError}");
        }

        //Equivale al AF3
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_15_AF3_DireccionNoEncontrada()  //este metodo lo hago fact ya que salta cuando pulso la confirmación de hacer la reseña (PressOkModalDialog) y no cuando hago el PressPublicarResena
        {
            //Arrange
            var createResena = new CreateResena_PO(_driver, _output);

            string tituloResena = "Grandes lecturas";
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "h@uclm.es";
            string telefono = "611223344";
            string expectedMessageError = "(*) Error! No se encuentra la dirección en la base de datos";

            //Act
            InitialStepsForResenaLibros_UIT();

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1 });
            listaLibros.FinalizarResena();

            createResena.LlenarResenaInfo(tituloResena, nombre, apellidos, direccion, telefono);
            createResena.LlenarResenaItems(libroId1, "5", "Reseña: Dune mola un monton. Recomendado");
            createResena.PressPublicarResena();
            createResena.PressOkModalDialog();

            //Assert
            Assert.True(createResena.CheckMessageError(expectedMessageError),
                $"Error: no se mostró el mensaje esperado: {expectedMessageError}");
        }

        //Equivale al AF03
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]       // Este método es para probar que el titulo empieza por "Reseña" 
        public void CU4_16_AF3_TituloResenaMalEmpezado()  //este metodo lo hago fact ya que salta cuando pulso la confirmación de hacer la reseña (PressOkModalDialog) y no cuando hago el PressPublicarResena
        {
            //Arrange
            var createResena = new CreateResena_PO(_driver, _output);

            string tituloResena = "Grandes lecturas";
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "peter@uclm.es";
            string telefono = "611223344";
            string expectedMessageError = "(*) ¡Error! El título de la reseña debe empezar por Reseña:";

            //Act
            InitialStepsForResenaLibros_UIT();

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1 });
            listaLibros.FinalizarResena();

            createResena.LlenarResenaInfo(tituloResena, nombre, apellidos, direccion, telefono);
            createResena.LlenarResenaItems(libroId1, "5", "Reseña: Dune mola un monton. Recomendado");
            createResena.PressPublicarResena();
            createResena.PressOkModalDialog();

            //Assert
            Assert.True(createResena.CheckMessageError(expectedMessageError),
                $"Error: no se mostró el mensaje esperado: {expectedMessageError}");
        }


        //Equivale al AF4 (donde se comprueba que persisten los datos cuando modificamos el carrito)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_17_AF4_ModifyResenaItems()   //Con este método compruebo que al modifcar los libros a la hora del Create siga poniendo los mismos datos que habia introducido en la reseña
        {
            //Arrange
            var createResena = new CreateResena_PO(_driver, _output);

            string tituloResena = "Reseña: Mola dune";
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "peter@uclm.es";
            string telefono = "611223344";

            //Act
            InitialStepsForResenaLibros_UIT();

            listaLibros.SeleccionarLibros(new List<string> { libroTitulo1, libroTitulo2 });
            listaLibros.FinalizarResena();

            createResena.LlenarResenaInfo(tituloResena, nombre, apellidos, direccion, telefono);
            createResena.PressModifyLibros();

            // Quitamos el segundo libro del carrito y volvemos al formulario
            listaLibros.ModificarCarrito(libroTitulo2);
            listaLibros.FinalizarResena();

            //Assert
            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTitulo1, libroTipo1, libroEditorial1, libroPrecio1 }
            };

            Assert.True(createResena.CheckListOfResenaItems(expectedResenaItems),
                "Error: la lista de libros a reseñar no se ha actualizado correctamente");

            Assert.True(createResena.CheckResenaInfo(tituloResena, nombre, apellidos, direccion, telefono),
                "Error: los datos introducidos en el formulario no se han conservado");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void CU4_BF_AF0_AF0_AF2() 
        {
            //Arrange
            var createResena = new CreateResena_PO(_driver, _output);
            var detailsResena = new DetailsResena_PO(_driver, _output);

            string tituloResena = "Reseña: Mola Dune";
            string nombre = "Peter";
            string apellidos = "Jackson";
            string direccion = "peter@uclm.es";
            string telefono = "611223344";

            string calificacion2 = "5";
            string descripcion2 = "Muy entretenido e interesante.";

            //Act

            InitialStepsForResenaLibros_UIT();  
            //1
            listaLibros.FilterLibros(libroTipo1, "");
            //2
            listaLibros.SeleccionarLibros(new List<string>{libroTitulo1});
            //3
            listaLibros.FilterLibros("", libroGenero2);
            //4
            listaLibros.SeleccionarLibros(new List<string>{libroTitulo2});
            //5
            listaLibros.ModificarCarrito(libroTitulo1);
            
            listaLibros.FinalizarResena();   

            createResena.LlenarResenaInfo(tituloResena, nombre, apellidos, direccion, telefono);    
            createResena.LlenarResenaItems(libroId2, calificacion2, descripcion2);
            createResena.PressPublicarResena();                                     
            createResena.PressOkModalDialog();
                                       

            //Assert

            Assert.True(detailsResena.CheckDetallesResena(
                tituloResena,
                $"{nombre} {apellidos}",
                direccion,
                telefono,
                DateTime.Now),
                "Error: los datos generales de la reseña no son los esperados");   

            var expectedResenaItems = new List<string[]>
            {
                new string[] { libroTitulo2, libroTipo2, libroEditorial2, $"{calificacion2} / 5", descripcion2, libroPrecio2 }
            };

            Assert.True(detailsResena.CheckListaDeLibros(expectedResenaItems),
                "Error: los libros reseñados no son los esperados");
        }
    } 

}