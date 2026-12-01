namespace Eventos3315298.Models
{
    public class Municipio
    {
        //metodos Get/Set automaticos
        public int MunicipioId {  get; set; }
        public string Nombre { get; set; } = "";

        //relacion con torneo
        public ICollection<Torneo> Torneos { get; set; } = new List<Torneo>();
    }
}
