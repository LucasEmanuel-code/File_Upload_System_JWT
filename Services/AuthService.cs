public class AuthService :  IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly JwtService _jwtService;

    public AuthService(IUserRepository userRepo, JwtService jwtService)
    {
        _userRepo = userRepo;
        _jwtService = jwtService;
    }

    public string Register(string email, string password)
    {
       var existingUser = _userRepo.GetByEmail(email);
        if (existingUser != null)
            throw new Exception("Email já registrado");

        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new Exception("Senha deve ter pelo menos 6 caracteres");

       var user = new User
        {
            Email = email,
            PasswordHash = PasswordHelper.HashPassword(password)
        };

        _userRepo.Add(user);

        return _jwtService.GenerateToken(user);
    }

    public string Login(string email, string password)
    {
        var user = _userRepo.GetByEmail(email);
        if (user == null || !PasswordHelper.VerifyPassword(password, user.PasswordHash))
            throw new Exception("Credenciais inválidas");

        return _jwtService.GenerateToken(user);
    }
}