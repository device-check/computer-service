using shared_kernel.Exceptions.ApplicationLayerExceptions;
using application.UseCases.ComputerPhysicalLocationUseCases;
using domain.Entities;
using tests.Helpers;

namespace tests.ApplicationTests.ComputerPhysicalLocationUseCaseTests
{
    public class WhenAddComputerPhysicalLocationUseCase
        : IClassFixture<ComputerPhysicalLocationRepositoryDummy>
    {
        private readonly ComputerPhysicalLocationRepositoryDummy
            _computerPhysicalLocationRepositoryDummy;

        public WhenAddComputerPhysicalLocationUseCase(
            ComputerPhysicalLocationRepositoryDummy
                computerPhysicalLocationRepositoryDummy)
        {
            _computerPhysicalLocationRepositoryDummy =
                computerPhysicalLocationRepositoryDummy;
        }

        [Fact]
        public async Task WithNullComputerPhysicalLocationShouldThrowApplicationLayerException()
        {
            // Arrange
            ComputerPhysicalLocation nullComputerPhysicalLocation = null;

            var useCase = new AddComputerPhysicalLocationUseCase(
                _computerPhysicalLocationRepositoryDummy);

            // Act + Assert
            var exception =
                await Assert.ThrowsAsync<ApplicationLayerException>(
                    () => useCase.ExecuteAsync(
                        nullComputerPhysicalLocation));

            Assert.True(exception is not null);
        }        
    }
}