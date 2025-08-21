internal class MenuItem
{
    public string Key { get; }
    public string Text { get; }

    public Action Action { get; }

    public MenuItem(string key, string text,Action action)
    {
        Key = key;
        Text = text;
   
        Action = action;
    }
}