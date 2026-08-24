namespace FirstApi.Utilities.Exceptions
{
    public class NotFoundException: ApplicationException
    {
        public string Source { get; set; }
        public override string ErrorCode => $"{Source.ToUpperInvariant()}_NOT_FOUND";
        public override int StatusCode => StatusCodes.Status404NotFound;

        public NotFoundException(string source, object key): 
            base($"{source} WITH KEY {key} NOT FOUND")  
        {
            Source = source ;
        }

        
    }
}
