namespace OnlineShop.Domain.Exceptions;

public class DomainRuleViolationException : Exception
{
    public string RuleCode { get; }

    public DomainRuleViolationException(string ruleCode, string message)
        : base(message)
    {
        RuleCode = ruleCode;
    }

    public DomainRuleViolationException(string ruleCode, string message, Exception innerException)
        : base(message, innerException)
    {
        RuleCode = ruleCode;
    }
}