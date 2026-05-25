def computeBonusThreshold(listItemsSold):
    j = 0
    newList = []
    while j < len(listItemsSold):
        newList.append(listItemsSold[j])
        j += 1
    newList.remove(max(newList))
    newList.remove(min(newList))
    sum = 0
    i = 0
    while i < len(newList):
        sum += newList[i]
        i += 1
    sum /= len(newList)
    print("bonus threshold for this pay roll is", sum)
    return sum

def computeWages(fixedWage, perItemWage, listItemsSold):
    # To be done by the student. This function will create, populate and return a list named wages. In the description below, substitute in the word ‘list’ for each occurrence of the word ‘array’
    wages = []
    i = 0
    bonus = computeBonusThreshold(listItemsSold)

    while i < len(listItemsSold):
        wages.append(fixedWage + (perItemWage * listItemsSold[i]))
        if listItemsSold[i] > bonus: #make sure 51 is replaced by the value returned by computeBonusThreshold(...)
            wages[i] *= 1.1
        i += 1
    return wages

def displayWages(listWages):
    print("Wages for each employee are as follows: ")
    i = 0
    while i < len(listWages):
        print("Wages for employee", i, "are", round(listWages[i], 2))
        i += 1
# to be done by student


def main():
    soldItems = [48, 50, 37, 62, 38, 70, 55, 37, 64, 60]
    # call method to compute wages
    fixedWage = 10.0
    perItemWage = 1.5
    displayWages(computeWages(fixedWage, perItemWage, soldItems))

    # Todo: call method computeWages, send it fixedWag, perItemWage and soldItems.  Save the returned list of wages in a list named listWges
    # NOTE: comuteWages will use computeBonusThreshold function as a helper function


main()