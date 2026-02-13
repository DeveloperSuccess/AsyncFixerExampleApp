using Infrastructure;
using MediatR;

namespace Application.Test
{
    internal class TestFailureCommandHandler : IRequestHandler<TestFailureCommand>
    {
        private readonly ITestContext _context;

        public TestFailureCommandHandler(ITestContext context)
        {
            _context = context;
        }

        public async Task Handle(TestFailureCommand request, CancellationToken cancellationToken)
        {
            _context.Tests
                    .Where(t => t.FileId == Guid.NewGuid())
                    .Where(t => t.FileId != Guid.Empty)
                    .ToList();
        }
    }
}
