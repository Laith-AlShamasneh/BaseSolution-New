using Base.Application.Common.Constants;

namespace Base.Application.Contracts.System;

public interface IMessageProvider
{
    string Get(SystemMessage message);
}
