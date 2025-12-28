bool isSumEqualTo10 = false;
for (int i = 1; i <= 10; i++)
{
    for( int k = 1; k <= 10; k++)
    {
        for (int j = 1; j <= 10; j++)
        {
            int sum = i + j;
            if (sum == 10)
            {
                isSumEqualTo10 = true;
                break;
            }
        }
        if (isSumEqualTo10)
        {
            break;
        }
    }
    if (isSumEqualTo10)
    {
        break;
    }
}