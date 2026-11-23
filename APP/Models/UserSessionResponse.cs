using System.ComponentModel;

namespace APP.Models
{
    public class UserSessionResponse
    {
        public int AuthenticatedUserId { get; set; }

        public int UserId { get; set; }

        [DisplayName("User Name")]
        public string UserName { get; set; }

        public double Score { get; set; }

        [DisplayName("Score")]
        public string ScoreText { get; set; }
    }
}
