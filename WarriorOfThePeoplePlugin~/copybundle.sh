firstattempt=true
userpath=""

currentdir=$(pwd)

echo ""
echo "finding bundle. . ."

userpath="../../../../../"
currentdir=$(pwd)

cd ${userpath}Library/com.unity.addressables/aa/Windows/StandaloneWindows64/

bundle=$(find . -maxdepth 1 -name "*defaultlocalgroup*")
bundle=${bundle#./}

cd ${currentdir}

echo "copying bundles to project resources"
cp "${userpath}Library/com.unity.addressables/aa/Windows/StandaloneWindows64/${bundle}" "./resources/main.bundle"
echo "done! ! !"