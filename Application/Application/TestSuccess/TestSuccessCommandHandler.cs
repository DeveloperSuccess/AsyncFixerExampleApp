using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Test
{
    internal class TestSuccessCommandHandler : IRequestHandler<TestSuccessCommand>
    {
        private readonly ITestContext _context;

        public TestSuccessCommandHandler(ITestContext context)
        {
            _context = context;
        }

        public async Task Handle(TestSuccessCommand request, CancellationToken cancellationToken)
        {
            _context.Tests
                    .Where(t => t.FileId == Guid.NewGuid())
                    .Where(t => t.FileId != Guid.Empty)
                    .ToList();
        }
    }
}
