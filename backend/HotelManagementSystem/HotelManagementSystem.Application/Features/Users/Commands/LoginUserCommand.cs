using HotelManagementSystem.Application.Features.Users.DTOs;
using HotelManagementSystem.Application.Interface;
using HotelManagementSystem.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Users.Commands
{
    // Command: Login user input with email and password
    public class LoginUserCommand : IRequest<AuthResponseDto>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // Handler: Implements the login logic and generates the JWT token
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponseDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _tokenGenerator;

        public LoginUserCommandHandler(ApplicationDbContext context, IPasswordHasher passwordHasher, IJwtTokenGenerator tokenGenerator)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<AuthResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            // check if the user exists in the database by email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);
            if (user == null)
            {
                throw new Exception("The email or password is incorrect!");
            }

            // check if the password is correct
            var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new Exception("The email or password is incorrect!");
            }

            // generate JWT token
            var token = _tokenGenerator.GenerateToken(user.Id, user.FullName, user.Email);

            // return the authentication response with user details and token to the client
            return new AuthResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Token = token
            };
        }
    }
}
