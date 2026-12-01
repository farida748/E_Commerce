using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public IReadOnlyList<Error> Errors { get; }

        protected Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }
            
        public static Result Ok() => new Result(true, Array.Empty<Error>());
        public static Result Fail(Error error) => new Result(false, new List<Error> { error });
        public static Result Fail(IReadOnlyList<Error> errors) => new Result(false, errors);





    }
    public class Result<T> : Result
    {
        private readonly T _value;
        public T Value => IsSuccess ? _value : throw new InvalidOperationException("Value is not available when result is not successful.");
        private Result(bool isSuccess, T value, IReadOnlyList<Error> errors) : base(isSuccess, errors)
        {
            _value = value!;
        }
        private Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            _value = default!;

        }
        private Result(Error error) : base(false, new List<Error> { error })
        {
            _value = default!;
        }
        public static Result<T> Ok(T value) => new Result<T>(true, value, Array.Empty<Error>());
        public static new Result<T> Fail(Error error) => new Result<T>( error );
        public static new Result<T> Fail(IReadOnlyList<Error> errors) => new Result<T>( errors);


        public static implicit operator Result<T>(T value) => Ok(value);
        public static implicit operator Result<T>(Error error) => Fail(error);
    }
}
