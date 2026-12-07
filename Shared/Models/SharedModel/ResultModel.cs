namespace Shared.Models.SharedModel
{
    public class ResultModel<T>
    {
        public bool  IsSuccess { get; set; }
        public T  Model { get; set; }
        public string  Message { get; set; }
    }
}
