using domain.Entities;
using domain.Exceptions;
using shared_kernel.Exceptions.DomainLayerExceptions;

namespace tests.DomainTests
{
    public class WhenSettingRoom
    {

        [Fact]
        public void WithNullRoomNameShouldThrowDomainException()
        {
            // Arrange
            string invalidRoomName = null;

            // Act + Assert
            Assert.Throws<BusinessRuleViolationException>(() =>
            {
                Room room = new(invalidRoomName);
            });
        }

        [Fact]
        public void WithValidRoomNameShouldBeDefinedInUpperCaseFormat()
        {
            // Arrange
            string validRoomName = "teChnoloGY rOom";

            // Act
            Room room = new(validRoomName);

            // Assert
            Assert.True(room.GetName() == validRoomName.ToUpper());
        }
    }
}
