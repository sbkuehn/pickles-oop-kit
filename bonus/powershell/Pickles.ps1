<#
.SYNOPSIS
    Pickles in PowerShell: the same dog, the same ideas, a different accent.
    PowerShell has had classes since version 5.0. This script targets PowerShell 7+.
.EXAMPLE
    ./Pickles.ps1
.EXAMPLE
    ./Pickles.ps1 -Command feed
.EXAMPLE
    ./Pickles.ps1 -Command say -Message 'hello from PowerShell'
#>
param(
    [ValidateSet('hello', 'bark', 'feed', 'say', 'zoo')]
    [string] $Command = 'hello',

    [string] $Message = 'Woof?'
)

class Art {
    # Draws a speech bubble around text, wrapped to a sensible width.
    static [string] Bubble([string] $Text) {
        $width = 38
        $lines = [System.Collections.Generic.List[string]]::new()
        $current = ''
        foreach ($word in ($Text -split '\s+')) {
            if (-not $word) { continue }
            if ($current.Length -gt 0 -and ($current.Length + 1 + $word.Length) -gt $width) {
                $lines.Add($current)
                $current = ''
            }
            if ($current) { $current = "$current $word" } else { $current = $word }
        }
        if ($current -or $lines.Count -eq 0) { $lines.Add($current) }

        $w = 0
        foreach ($line in $lines) { if ($line.Length -gt $w) { $w = $line.Length } }

        $out = [System.Collections.Generic.List[string]]::new()
        $out.Add('  ' + ('_' * ($w + 2)))
        if ($lines.Count -eq 1) {
            $out.Add(' < ' + $lines[0].PadRight($w) + ' >')
        }
        else {
            for ($i = 0; $i -lt $lines.Count; $i++) {
                $left = '|'; $right = '|'
                if ($i -eq 0) { $left = '/'; $right = '\' }
                elseif ($i -eq $lines.Count - 1) { $left = '\'; $right = '/' }
                $out.Add(' ' + $left + ' ' + $lines[$i].PadRight($w) + ' ' + $right)
            }
        }
        $out.Add('  ' + ('-' * ($w + 2)))
        return ($out -join "`n")
    }
}

class Animal {
    hidden [string] $_name                       # hidden: PowerShell's "please don't touch"

    Animal([string] $name) {
        $this.SetName($name)
    }

    [string] GetName() { return $this._name }

    [void] SetName([string] $value) {            # the bouncer
        if ([string]::IsNullOrWhiteSpace($value) -or $value.Length -gt 30) {
            throw 'Every good dog needs a real name (1 to 30 characters).'
        }
        $this._name = $value.Trim()
    }

    [void] Breathe() { Write-Host "$($this._name) breathes in... and out." }

    [void] Speak() { Write-Host 'Generic sound' }   # kids override this one
}

class Dog : Animal {
    [int]  $Age
    [bool] $IsHungry = $true                     # default value
    hidden [int] $_energy = 4

    Dog([string] $name, [int] $age) : base($name) {  # constructor, with papers
        $this.Age = $age
    }

    [int]  GetDogYears() { return $this.Age * 7 }    # returns an int

    [void] Feed() {                                  # void, but changes state
        $this.IsHungry = $false
        $this._energy = [Math]::Min(10, $this._energy + 3)
    }

    [string] Render([string] $message) {
        $eyes  = if ($this.IsHungry) { 'o    o' } else { '^    ^' }
        $mouth = if ($this.IsHungry) { '   ()   ' } else { '  \__/  ' }
        $pad   = ' ' * 8
        $initial = $this.GetName().Substring(0, 1).ToUpperInvariant()
        $art = @(
            '   __         __'
            '  /  \_______/  \'
            '  \__/       \__/'
            "    |  $eyes  |"
            '    |   (__)   |'
            "     \$mouth/"
            '      \______/'
            "     __|[$initial] |__"
            '    /          \'
            '   |  |      |  |'
            '   |__|______|__|'
            '     (__)  (__)'
        )
        $lines = @()
        if ($message) { $lines += [Art]::Bubble($message), '      \', '       \' }
        foreach ($row in $art) { $lines += $pad + $row }
        $energy = ('#' * $this._energy).PadRight(10, '.')
        $lines += "$pad$($this.GetName()) | age $($this.Age) | hungry: $($this.IsHungry) | energy [$energy]"
        return $lines -join "`n"
    }

    [void] Speak() { Write-Host $this.Render('Woof') }   # same call, dog answer
}

class Cat : Animal {
    Cat([string] $name) : base($name) { }

    [void] Speak() {                                      # same call, cat answer
        Write-Host ([Art]::Bubble('Meow. (This is judgment.)'))
        Write-Host '     \'
        Write-Host '      \   /\_/\'
        Write-Host '          ( -.- )'
        Write-Host "           > ^ <   $($this.GetName())"
    }
}

$pickles = [Dog]::new('Pickles', 3)

switch ($Command) {
    'hello' { Write-Host $pickles.Render('Hi from PowerShell! Same dog, different accent.') }
    'bark'  { Write-Host $pickles.Render('Woof!') }
    'feed'  { $pickles.Feed(); Write-Host $pickles.Render('Best. Human. Ever.') }
    'say'   { Write-Host $pickles.Render($Message) }
    'zoo'   {
        foreach ($animal in @($pickles, [Cat]::new('Mochi'))) {   # one loop, two answers
            $animal.Speak()
            Write-Host ''
        }
    }
}
