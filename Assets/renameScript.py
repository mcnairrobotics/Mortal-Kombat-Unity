import glob
import os

path = r"D:\Mortal Kombat\Assets\Sprites\Goro\\"
previousName = "LiuKang"
# search text files starting with the word "LiuKang"
pattern = path + previousName + "*.anim"

# List of the files that match the pattern
result = glob.glob(pattern)

# Iterating the list with the count
count = 1
for file_name in result:
    old_name = file_name
    nameOfValue = old_name[len(path)+len(previousName):len(old_name)]
    new_name = path + 'Goro' +nameOfValue
    os.rename(old_name, new_name)
    count = count + 1

# printing all revenue txt files
res = glob.glob(path + "revenue" + "*.txt")
for name in res:
    print(name)
