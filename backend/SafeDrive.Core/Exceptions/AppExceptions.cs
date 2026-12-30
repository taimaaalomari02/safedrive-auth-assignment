namespace SafeDrive.Core.Exceptions
{
    public class AppExceptions
    {
        public class ConflictException(string message) : Exception(message);
        public class BadRequestException(string message) : Exception(message); //to solve error in current password convert status code from 409 to 400

    }
}
