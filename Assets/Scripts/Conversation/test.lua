-- Sound module
local SoundFolder = Assets.Sounds

function FindSoundPath(SoundName: String)
    local SoundSplit = string.split("/")
    local CurrentPath = nil
    for _, Path in pairs(SoundSplit) do
        CurrentPath = CurrentPath:FindFirstChild(Path)
    end
end

-- Conversation module
local Sound = require(GlobalModules.Sounds)

function ConversationSounds(Sounds)
    while talking do
        local RandomSound = Sounds[math.random(0, #Sounds)] 
        local PlaySound = Sound.PlaySound(RandomSound)
        repeat wait() until not PlaySound.Playing
    end
end

-- Character info module
local CharacterInfo = {
    Darren = {
        Name = "Darren",
        Image = "AssetId",
        Font = Enum.Font.Whatever,
        Colour = "ColourValue",
        Sounds = {
            "DarrenTalk1",
            "DarrenTalk2",
            "DarrenTalk3",
            "DarrenTalk4",
        }
    }
}

return CharacterInfo