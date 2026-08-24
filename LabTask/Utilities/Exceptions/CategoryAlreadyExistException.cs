namespace FirstApi.Utilities.Exceptions
{
    public class CategoryAlreadyExistException: ApplicationException
    {
        public override string ErrorCode { get => "CATEGORY_ALREADY_EXISTS";}
        public override int StatusCode { get => StatusCodes.Status409Conflict;}
        public CategoryAlreadyExistException(string name) : base($"CATEGORY WTH {name} IS ALREADY EXIST")
        {
            
        }

        
    }
}
