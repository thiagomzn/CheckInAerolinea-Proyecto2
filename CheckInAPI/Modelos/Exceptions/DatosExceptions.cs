namespace CheckInAerolinea.Modelos.Exceptions
{
    // Excepciones de datos inválidos. Las lanzan los constructores de los modelos y las
// atrapan los servicios, que las convierten en el mensaje de la tupla (nunca salen
// hacia el framework).
public class DatosException : Exception
    {
        public DatosException(string mensaje) : base(mensaje) { }
    }

    public class DatosInvalidosException : DatosException
    {
        // Indica qué campo falló y cuál fue el problema.
        public string Campo { get; }
        public string Error { get; }

        public DatosInvalidosException(string campo, string error)
            : base($"El campo {campo} tiene un error: {error}")
        {
            Campo = campo;
            Error = error;
        }
    }
}
