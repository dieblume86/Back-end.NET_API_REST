namespace Dot.Net.WebApi.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }    //Retirer car via identity framework
        public string Fullname { get; set; }
        public string Role{ get; set; }
    }
}