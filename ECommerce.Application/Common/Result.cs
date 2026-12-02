using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Common
{
    public class Result
    {
        protected Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public bool IsSuccess { get;}
        public IReadOnlyList<Error> Errors { get; }


        public static Result Ok()
        {
            return new Result(true, Array.Empty<Error>());
        }

        public static Result Fail(Error error)
        {
            return new Result(false, new[] { error });
        }

        public static Result Fail(IReadOnlyList<Error> errors)
        {
            return new Result(false, errors);
        }
    }
    //--------------------------------------------------------------------------------------------
    public class Result<TValue> : Result
    {
        public TValue Data { get; set; }
    
        public Result(TValue value) : base(true, Array.Empty<Error>())
        {
            Data = value;
        }

        public Result(Error error) : base(false, new[] { error })
        {
            Data = default!;
        }
        public Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            Data = default!;
        }

        public static Result<TValue> Ok(TValue value)
        {
            return new Result<TValue>(value);
        }

        public static Result<TValue> Fail(Error error)
        {
            return new Result<TValue>(error);
        }

        public static Result<TValue> Fail(IReadOnlyList<Error> errors)
        {
            return new Result<TValue>(errors);
        }

    }

}
