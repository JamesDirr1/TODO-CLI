namespace Todo.Core.Exceptions;

public class DomainValidationException(string message) : Exception(message);