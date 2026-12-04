namespace SpyBasic.Lib;

public enum SpyCommand
{
    ChangeCodename,
    ChangeTarget,
    SendReport
}

public class CommandEventArgs : EventArgs
{
    public string SpyId { get; }
    public SpyCommand Command { get; }
    public string? Value { get; }

    public CommandEventArgs(
        string spyId,
        SpyCommand command,
        string? value = null)
    {
        SpyId = spyId;
        Command = command;
        Value = value;
    }
}

public class StateChangedEventArgs : EventArgs
{
    public string SpyId { get; }
    public string PropertyName { get; }
    public string? OldValue { get; }
    public string? NewValue { get; }

    public StateChangedEventArgs(
        string spyId,
        string propertyName,
        string? oldValue,
        string? newValue)
    {
        SpyId = spyId;
        PropertyName = propertyName;
        OldValue = oldValue;
        NewValue = newValue;
    }
}

public class ReportEventArgs : EventArgs
{
    public string SpyId { get; }
    public string Message { get; }
    public DateTime Timestamp { get; }

    public ReportEventArgs(string spyId, string message)
    {
        SpyId = spyId;
        Message = message;
        Timestamp = DateTime.UtcNow;
    }
}

public class Spy
{
    public string Id { get; }

    public string CurrentCodename { get; private set; } = "Unknown";

    public string CurrentTarget { get; private set; } = "None";

    public event EventHandler<StateChangedEventArgs>? StateChanged;

    public event EventHandler<ReportEventArgs>? ReportSubmitted;

    public Spy(string id)
    {
        Id = id;
    }

    public void Connect(Radio radio)
    {
        radio.CommandIssued += OnCommandIssued;
    }

    private void OnCommandIssued(object? sender, CommandEventArgs e)
    {
        if (e.SpyId != Id)
            return;

        switch (e.Command)
        {
            case SpyCommand.ChangeCodename:
                ChangeCodename(e.Value!);
                break;

            case SpyCommand.ChangeTarget:
                ChangeTarget(e.Value!);
                break;

            case SpyCommand.SendReport:
                SendReport();
                break;
        }
    }

    //TODO
    private void ChangeCodename(string codename)
    {
        throw new NotImplementedException();
    }

    //TODO
    private void ChangeTarget(string target)
    {
        throw new NotImplementedException();
    }

    //TODO
    private void SendReport()
    {
        throw new NotImplementedException();
    }

    public void Disconnect(Radio radio)
    {
        radio.CommandIssued -= OnCommandIssued;
    }
}

public class Radio : IDisposable
{
    private readonly Dictionary<string, Spy> _spies = new();

    public event EventHandler<CommandEventArgs>? CommandIssued;

    public event EventHandler<StateChangedEventArgs>? SpyStateChanged;

    public event EventHandler<ReportEventArgs>? ReportReceived;

    public void RegisterSpy(Spy spy)
    {
        if (_spies.ContainsKey(spy.Id))
            throw new InvalidOperationException(
                $"Spy {spy.Id} is already registered.");

        _spies.Add(spy.Id, spy);

        spy.Connect(this);

        spy.StateChanged += OnSpyStateChanged;
        spy.ReportSubmitted += OnReportSubmitted;
    }

    public void ChangeSpyCodename(string spyId, string codename)
    {
        SendCommand(spyId, SpyCommand.ChangeCodename, codename);
    }

    public void ChangeSpyTarget(string spyId, string target)
    {
        SendCommand(spyId, SpyCommand.ChangeTarget, target);
    }

    public void RequestReport(string spyId)
    {
        SendCommand(spyId, SpyCommand.SendReport);
    }

    //TODO
    private void SendCommand(
        string spyId,
        SpyCommand command,
        string? value = null)
    {
        throw new NotImplementedException();
    }

    private void OnSpyStateChanged(
        object? sender,
        StateChangedEventArgs e)
    {
        SpyStateChanged?.Invoke(this, e);
    }

    private void OnReportSubmitted(
        object? sender,
        ReportEventArgs e)
    {
        ReportReceived?.Invoke(this, e);
    }

    public void Dispose()
    {
        foreach (var spy in _spies.Values)
        {
            spy.Disconnect(this);
            spy.StateChanged -= OnSpyStateChanged;
            spy.ReportSubmitted -= OnReportSubmitted;
        }

        _spies.Clear();
    }
}
