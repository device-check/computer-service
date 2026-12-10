using shared_kernel.Exceptions.ApplicationLayerExceptions;
using application.UseCases.RoomUseCases;
using domain.Entities;
using tests.Helpers;

namespace tests.ApplicationTests
{
    public class WhenAddRoomUseCase : IClassFixture<RoomRepositoryDummy>
    {
        private readonly RoomRepositoryDummy _roomRepositoryDummy;

        public WhenAddRoomUseCase(RoomRepositoryDummy roomRepositoryDummy)
        {
            _roomRepositoryDummy = roomRepositoryDummy;
        }

        [Fact]
        public async Task WithNullRoomShouldThrowApplicationLayerException()
        {
            // Arrange
            var useCase = new AddRoomUseCase(
                _roomRepositoryDummy);

            // Act + Assert
            var exception = await Assert.ThrowsAsync<ApplicationLayerException>(
                async () => await useCase.ExecuteAsync(null!));
        }

        //[Fact]
        //public async Task WithValidRoomShouldNotThrowException()
        //{
        //    // Arrange
        //    var room = new Room("Test");

        //    var useCase = new AddRoomUseCase(
        //        _roomRepositoryDummy);

        //    // Act
        //    var exception = await Record.ExceptionAsync(
        //        async () => await useCase.ExecuteAsync(room));

        //    // Assert
        //    Assert.Null(exception);
        //}
    }
}