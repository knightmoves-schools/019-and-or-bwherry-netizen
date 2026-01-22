namespace knightmoves;
public class Verifier
{
    
    public string Taxable(string state, bool taxExempt){
        if (state == "IA" && taxExempt == false) {
            return "is taxable";
        } else {
            return "";
        }
    }
    

    public string IsVehicle(bool hasWheels, bool canFly, bool canSwim){
        if (hasWheels == false && canFly == false && canSwim == false) {
            return "";
        } else {
            return "is vehicle";
        }
    }
    
}

