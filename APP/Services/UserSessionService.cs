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

        public void Add(int userId)
        {
            var user = _userService.Single(userId);
            if (user is not null)
            {
                var sessionUsers = Get();
                if (!sessionUsers.Any(su => su.UserId == user.Id && su.AuthenticatedUserId == _sessionService.AuthenticatedUserId))
                {
                    sessionUsers.Add(new UserSessionResponse
                    {
                        AuthenticatedUserId = _sessionService.AuthenticatedUserId,
                        UserId = user.Id,
                        UserName = user.UserName,
                        Score = user.Score,
                        ScoreText = user.Score.ToString("N1")
                    });
                    _sessionService.Set(KEY, sessionUsers);
                }
            }
        }

        public void Remove(int userId)
        {
            var sessionUsers = Get();
            var sessionUser = sessionUsers.FirstOrDefault(su => su.UserId == userId && su.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            if (sessionUser is not null)
            {
                sessionUsers.Remove(sessionUser);
                _sessionService.Set(KEY, sessionUsers);
            }
        }

        public void Clear()
        {
            var sessionUsers = Get();
            sessionUsers.RemoveAll(su => su.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionUsers);
        }
    }
}
