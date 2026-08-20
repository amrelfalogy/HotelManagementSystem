using HotelManagementSystem.Application.Features.Users.DTOs;
using HotelManagementSystem.Application.Interface;
using HotelManagementSystem.Domain.Entities;
using HotelManagementSystem.Infrastructure.Data; // need to add this for ApplicationDbContext
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Application.Features.Users.Commands
{
    // 1. Command: frontend sends this command to register a new user
    public class RegisterUserCommand : IRequest<AuthResponseDto>
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // 2. Command Handler: handles the command and performs the registration logic
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        //  Constructor (Dependency Injection)
        public RegisterUserCommandHandler(ApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // Check if the email already exists in the database
            var emailExists = await _context.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
            if (emailExists)
            {
                throw new Exception("The email is already registered!");
            }

            // Hash the password using the password hasher
            var hashedPassword = _passwordHasher.HashPassword(request.Password);

            // Create a new user entity and save it to the database
            var newUser = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = hashedPassword,
                IsActive = true
            };

            // Save the new user to the database
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync(cancellationToken);

            // Return the AuthResponseDto with the new user's information (without the password)
            return new AuthResponseDto
            {
                Id = newUser.Id,
                FullName = newUser.FullName,
                Email = newUser.Email,
                Token = "Token will be generated upon login"
            };
        }
    }
}
