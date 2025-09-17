public class Fund : Entity, IAggregateRoot
{
    public int FundId { get; private set; }
    public string Name { get; private set; }
    public decimal MinimumAmount { get; private set; }
    public string Category { get; private set; }

    private Fund()
    {
        Name = string.Empty;
        Category = string.Empty;
    }

    public Fund(int fundId, string name, decimal minimumAmount, string category)
    {
        FundId = fundId;
        Name = name;
        MinimumAmount = minimumAmount;
        Category = category;

        // Validaciones
        if (fundId <= 0)
            throw new ArgumentException("Fund ID must be greater than zero");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Fund name cannot be empty");

        if (minimumAmount <= 0)
            throw new ArgumentException("Minimum amount must be greater than zero");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be empty");
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Fund name cannot be empty");

        Name = newName;
    }

    public void UpdateMinimumAmount(decimal newAmount)
    {
        if (newAmount <= 0)
            throw new ArgumentException("Minimum amount must be greater than zero");

        MinimumAmount = newAmount;
    }

    public void UpdateCategory(string newCategory)
    {
        if (string.IsNullOrWhiteSpace(newCategory))
            throw new ArgumentException("Category cannot be empty");

        Category = newCategory;
    }
}