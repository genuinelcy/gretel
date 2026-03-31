#include <stdio.h>
int main(){
    int sNum, eNum;
    printf("Insert Start Number: ");
    scanf("%d", &sNum);
    printf("Insert End Number: ");
    scanf("%d", &eNum);
    printf("[START]\n");
   if( sNum < eNum){
     for(int i = sNum; i <= eNum; i++){
        for(int j = 1; j <= 9; j++){
            printf("%d x %d = %d\t", i, j, i*j);
                if(j == 9){
                    printf("\n");
                }
        }
                
    }
}
    printf("[END]");
    return 0;
}