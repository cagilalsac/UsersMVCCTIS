using APP.Models;
using CORE.Services;
using CORE.Session.Services;

namespace APP.Services
{
    public class UserSessionService
    {
        const string KEY = "UserSessoin";

        private readonly SessionService _sessionService;

        private IService<UserRequest, UserResponse> _userService;

        public UserSessionService(SessionService sessionService, IService<UserRequest, UserResponse> userService)
        {
            _sessionService = sessionService;
            _userService = userService;
        }

        public List<UserSessionResponse> Get()
        {
            var sessionUsers = _sessionService
                .Get<List<UserSessionResponse>>(KEY);
            if (sessionUsers is not null)
            {
                sessionUsers = sessionUsers.Where(
                    su => su.AuthenticatedUserId
                        == _sessionService.AuthenticatedUserId)
                            .ToList();
                if (sessionUsers.Count > 0)
                {
                    var minimumScoreText = sessionUsers
                        .Min(su => su.Score).ToString("N1");
                    var maximumScoreText = sessionUsers
                        .Max(su => su.Score).ToString("N1");
                    var averageScoreText = sessionUsers
                        .Average(su => su.Score).ToString("N1");
                    sessionUsers.Add(new UserSessionResponse
                    {
                        ScoreText = $"<b>Minimum Score:</b> {minimumScoreText}, " +
                                    $"<b>Maximum Score:</b> {maximumScoreText}, " +
                                    $"<b>Average Score:</b> {averageScoreText}"
                    });
                }
                return sessionUsers;
            }
            return new List<UserSessionResponse>();
        }
    }
}
